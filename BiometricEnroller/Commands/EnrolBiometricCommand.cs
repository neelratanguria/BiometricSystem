using BiometricEnroller.Enums;
using BiometricEnroller.Interfaces;
using BiometricEnroller.Models;
using BiometricEnroller.Models.DataTransfer;
using BiometricEnroller.Services;
using BiometricEnroller.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace BiometricEnroller.Commands
{
    public class EnrolBiometricCommand : AsyncCommandBase
    {
        private readonly IDeviceService _deviceService;
        private readonly IBiometricRepo _biometricRepo;
        private readonly IWindowService _windowService;
        EnrolmentViewModel _viewModel;

        public EnrolBiometricCommand(EnrolmentViewModel viewModel, IBiometricRepo biometricRepo, IDeviceService deviceService, IWindowService windowService)
        {
            _deviceService = deviceService;
            _biometricRepo = biometricRepo;
            _windowService = windowService;
            _viewModel = viewModel;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            var a = Thread.CurrentThread.ManagedThreadId;
            (BiometricEnum bodyPart, bool isEnrolled) = _viewModel.SelectedBiometric;
            // if already enrolled - check if user wants to replace

            if (isEnrolled)
            {
                string sMessageBoxText = "Would you like to update this biometric?";
                string sCaption = "Update Biometric";

                MessageBoxButton btnMessageBox = MessageBoxButton.YesNo;
                MessageBoxImage icnMessageBox = MessageBoxImage.Warning;

                MessageBoxResult rsltMessageBox = MessageBox.Show(sMessageBoxText, sCaption, btnMessageBox, icnMessageBox);

                if (rsltMessageBox == MessageBoxResult.No)
                {
                    return;
                }
            }

            // render popup for enrolment process
            // keep handle to dispose of popup later
            int handle = _windowService.ShowPopup(_viewModel);

            try 
            { 
                EnrolmentViewModel.DoEvents();
                Models.EnrolmentResult result = await _deviceService.Enrol();
                _viewModel.Quality = result.Quality;
                EnrolmentViewModel.DoEvents();

                switch(result.Result)
                {
                    case EnrolmentResultType.Timeout:
                        MessageBox.Show("Timeout, start again");
                        _windowService.PopupTaskCompleted.Invoke(this, new Events.PopupTaskCompletedEventArgs(handle));
                        return;
                    case EnrolmentResultType.LowQuality:
                        MessageBox.Show("Low Quality, start again");
                        _windowService.PopupTaskCompleted.Invoke(this, new Events.PopupTaskCompletedEventArgs(handle));
                        return;
                    case EnrolmentResultType.Success:
                        MessageBox.Show("Success");
                        _windowService.PopupTaskCompleted.Invoke(this, new Events.PopupTaskCompletedEventArgs(handle));
                        break;
                }

                var biometric = new BaseEnrolmentDto
                (
                    result.Payload,
                    bodyPart.ToString(),
                    result.Manufacturer
                );

                var enrolments = isEnrolled ? await _biometricRepo.UpdateBiometric(biometric) : await _biometricRepo.EnrolBiometric(biometric);
                var biometrics = enrolments
                    .Where(e => e.manufacturer == "Hikvision")
                    .Select(e =>
                    {
                        Enum.TryParse(e.bodyPart, out BiometricEnum bodyPart);
                        var biometric = new Biometric
                        {
                            Manufacturer = e.manufacturer,
                            BodyPart = bodyPart,
                            Signature = e.signature,
                        };

                        return biometric;
                    });
                _viewModel.PopulateBiometrics(biometrics);
            }
            catch
            {

            }
            finally
            {
                _viewModel.ClearFingerprints();
            }
        }
    }
}
