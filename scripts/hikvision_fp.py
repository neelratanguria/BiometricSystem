"""
Python helper to connect to Hikvision FPModule SDK via ctypes and read a fingerprint template.

Notes:
- Must run on Windows. WPF project is .NET and only runs on Windows; the native SDK DLLs are Windows binaries.
- Make sure the correct-arch DLL is accessible in PATH or in the same folder as the script:
  - 64-bit: FPModule_SDK_x64.dll
  - 32-bit: FPModule_SDK.dll
- This script mirrors the C# wrapper in `Utils/FPutils*.cs`.

Usage: run from Windows PowerShell or CMD with Python 3.8+ (64-bit Python for x64 DLL).
"""

import ctypes
import sys
import os
import base64

# Constants from FPutils.cs
FP_SUCCESS = 0
FP_FTP_MAX = 512
FP_IMAGE_WIDTH = 256
FP_IMAGE_HEIGHT = 360
FP_BMP_HEADER = 1078

# Choose DLL name based on Python pointer size
script_dir = os.path.dirname(os.path.abspath(__file__))

# On Windows load real DLL; on other platforms provide a mock implementation
if sys.platform == "win32":
    # Choose DLL name based on Python pointer size
    if ctypes.sizeof(ctypes.c_void_p) == 8:
        DLL_NAME = "FPModule_SDK_x64.dll"
    else:
        DLL_NAME = "FPModule_SDK.dll"

    # Try to load the DLL from known locations
    possible_paths = [os.path.join(script_dir, '..', 'BiometricEnroller', 'Libraries', DLL_NAME), os.path.join(script_dir, DLL_NAME), DLL_NAME]

    loaded = None
    dll_path = None
    for p in possible_paths:
        try:
            # prefer WinDLL for stdcall-style exports
            try:
                loaded = ctypes.WinDLL(p)
            except Exception:
                loaded = ctypes.CDLL(p)
            dll_path = p
            break
        except OSError as e:
            print(f"Could not load DLL '{p}': {e}")
            continue

    if loaded is None:
        raise OSError(f"Could not load DLL '{DLL_NAME}'. Ensure it's on PATH or next to the script. Tried: {possible_paths}")

    lib = loaded
else:
    # Provide a mock implementation so the script can run on macOS (developer/dev machine)
    dll_path = "<mock>"

    class MockLib:
        def __init__(self):
            # store a fake template for repeated calls
            self._template = os.urandom(FP_FTP_MAX)

        def FPModule_OpenDevice(self):
            return FP_SUCCESS

        def FPModule_CloseDevice(self):
            return FP_SUCCESS

        def FPModule_GetDeviceInfo(self, buf_ptr):
            # write a fake device string into the buffer pointer if provided
            info = b"Mock Hikvision Device v1.0\x00"
            try:
                # buf_ptr can be a ctypes.c_char_p or writable buffer - attempt to write
                if isinstance(buf_ptr, ctypes.c_char_p):
                    # can't write directly to c_char_p from Python - skip
                    return FP_SUCCESS
                else:
                    # assume it's an array type
                    for i, b in enumerate(info):
                        buf_ptr[i] = b
                    return FP_SUCCESS
            except Exception:
                return FP_SUCCESS

        def FPModule_FpEnroll(self, template_ptr):
            # fill provided pointer buffer with deterministic bytes
            try:
                # template_ptr is POINTER(c_ubyte)
                for i in range(FP_FTP_MAX):
                    template_ptr[i] = self._template[i]
                return FP_SUCCESS
            except Exception:
                return 3  # enrol fail

        def FPModule_GetQuality(self, template_ptr):
            # return a plausible quality score
            return 85

    lib = MockLib()

if sys.platform == "win32":
    # Define ctypes signatures only when using the real Windows DLL
    # int FPModule_OpenDevice()
    lib.FPModule_OpenDevice.restype = ctypes.c_int
    lib.FPModule_OpenDevice.argtypes = []

    # int FPModule_CloseDevice()
    lib.FPModule_CloseDevice.restype = ctypes.c_int
    lib.FPModule_CloseDevice.argtypes = []

    # int FPModule_GetDeviceInfo(byte[] pbyDeviceInfo)
    lib.FPModule_GetDeviceInfo.restype = ctypes.c_int
    lib.FPModule_GetDeviceInfo.argtypes = [ctypes.c_char_p]

    # int FPModule_FpEnroll(byte[] pbyFpTemplate)
    lib.FPModule_FpEnroll.restype = ctypes.c_int
    lib.FPModule_FpEnroll.argtypes = [ctypes.POINTER(ctypes.c_ubyte)]

    # int FPModule_GetQuality(byte[] pbyFpTemplate)
    lib.FPModule_GetQuality.restype = ctypes.c_int
    lib.FPModule_GetQuality.argtypes = [ctypes.POINTER(ctypes.c_ubyte)]
else:
    # On non-Windows, we assume lib is a MockLib; no signature setup needed
    pass


def open_device():
    return lib.FPModule_OpenDevice() == FP_SUCCESS


def close_device():
    return lib.FPModule_CloseDevice() == FP_SUCCESS


def get_device_info():
    buf = (ctypes.c_char * 64)()
    rc = lib.FPModule_GetDeviceInfo(ctypes.cast(buf, ctypes.c_char_p))
    if rc != FP_SUCCESS:
        raise RuntimeError(f"FPModule_GetDeviceInfo failed with code {rc}")
    # decode cleanup: C# used Encoding.Default.GetString(info)
    raw = bytes(buf)
    # strip trailing zeros
    raw = raw.split(b"\x00", 1)[0]
    try:
        return raw.decode('utf-8')
    except UnicodeDecodeError:
        try:
            return raw.decode('gbk')
        except:
            return raw.decode('latin1', errors='replace')


def enrol_template():
    # allocate buffer for template
    template = (ctypes.c_ubyte * FP_FTP_MAX)()

    rc = lib.FPModule_FpEnroll(template)
    if rc == FP_SUCCESS:
        # get quality
        quality = lib.FPModule_GetQuality(template)
        # convert to bytes
        b = bytes(template)
        # trim or use full length (C# uses whole 512 bytes)
        b64 = base64.b64encode(b).decode('ascii')
        return {
            'result_code': rc,
            'quality': quality,
            'template_base64': b64,
            'raw': b
        }
    else:
        return {'result_code': rc}


if __name__ == '__main__':
    print(f"Using DLL: {dll_path}")

    print("Opening device...")
    ok = open_device()
    if not ok:
        print("Failed to open device. Make sure device is connected and correct DLL is used.")
        sys.exit(2)

    try:
        info = get_device_info()
        print("Device info:", info)

        print("Starting enrol (this will block until enrol completes or the device reports timeout).")
        result = enrol_template()
        if result.get('result_code') == FP_SUCCESS:
            print("Enrolment success. Quality:", result.get('quality'))
            print("Template base64 (first 120 chars):", result.get('template_base64')[:120])
        else:
            print("Enrolment failed with code:", result.get('result_code'))

    finally:
        close_device()
        print("Device closed.")
