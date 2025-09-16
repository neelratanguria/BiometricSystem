using BiometricEnroller.Enums;
using BiometricEnroller.Interfaces;
using BiometricEnroller.Models;
using BiometricEnroller.Services;
using BiometricEnroller.Stores;
using BiometricEnroller.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace BiometricEnroller.Commands
{
    public class SelectManufacturerCommand : AsyncCommandBase
    {
        private readonly IBiometricRepo _biometricRepo;
        private readonly NavigationStore _navigationStore;
        private readonly IWindowService _windowService;
        public SelectManufacturerCommand(NavigationStore navigationStore, IBiometricRepo biometricRepo, IWindowService windowService)
        {
            _navigationStore = navigationStore;
            _biometricRepo = biometricRepo;
            _windowService = windowService;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            string? manufacturerName = parameter as string;
            Enum.TryParse(manufacturerName, out ManufacturerName name);
            IEnumerable<Biometric> biometrics;
            EnrolmentInfo enrolmentInfo;

            switch (name)
            {
                case ManufacturerName.Hikvision:
                    var biometricsGet = (await _biometricRepo.GetEnrolments());
                    biometrics = biometricsGet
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

                    enrolmentInfo = new EnrolmentInfo
                    {
                        Biometrics = biometrics
                    };

                    _navigationStore.CurrentViewModel = new EnrolmentViewModel(enrolmentInfo, new HikvisionDeviceService(), _biometricRepo, _windowService, _navigationStore);

                    return;
                case ManufacturerName.Morpho:
                    biometrics = new List<Biometric>();
                    /*
                    biometrics = (await _biometricRepo.GetEnrolments())
                       .Where(e => e.manufacturer == "Morpho")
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
                    */
                    enrolmentInfo = new EnrolmentInfo
                    {
                        Biometrics = biometrics
                    };

                    //navigationStore.CurrentViewModel = new EnrolmentViewModel(enrolmentInfo, new MorphoDeviceService(), _biometricRepo, _windowService, _navigationStore);

                    return;
            }
        }
    }
}
