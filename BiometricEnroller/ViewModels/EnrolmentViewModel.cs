using BiometricEnroller.Commands;
using BiometricEnroller.Enums;
using BiometricEnroller.Events;
using BiometricEnroller.Interfaces;
using BiometricEnroller.Models;
using BiometricEnroller.Stores;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace BiometricEnroller.ViewModels
{
    public class EnrolmentViewModel : ViewModelBase
    {
        private readonly IDeviceService _deviceService;
        private readonly IBiometricRepo _biometricRepo;
        private readonly IWindowService _windowService;
        private readonly NavigationStore _navigationStore;

        private BitmapImage _fingerprint1;
        private BitmapImage _fingerprint2;
        private BitmapImage _fingerprint3;
        private bool _isConnected;
        private bool _canEnrol; // connected and finger is selected
        private int _fingerIndex;
        private double _quality;

        public EventHandler<BiometricClickedEventArgs> BiometricClicked; // to alert other checkboxes that a box has been checked
        public ICommand ConnectCommand { get; }
        public ICommand EnrolCommand { get; }
        public ICommand GoBackCommand { get; }
        public BitmapImage Fingerprint1 { get => _fingerprint1; set => SetProperty(ref _fingerprint1, value); }
        public BitmapImage Fingerprint2 { get => _fingerprint2; set => SetProperty(ref _fingerprint2, value); }
        public BitmapImage Fingerprint3 { get => _fingerprint3; set => SetProperty(ref _fingerprint3, value); }
        public double Quality { get => _quality; set => SetProperty(ref _quality, value); }
        public IList<BiometricItemViewModel> LeftHand { get; set; }
        public IList<BiometricItemViewModel> RightHand { get; set; }
        public (BiometricEnum bodyPart, bool isEnrolled) SelectedBiometric { get; set; }
        public bool IsConnected
        {
            get => _isConnected; set => SetProperty(ref _isConnected, value); 
        }
        public bool CanEnrol
        {
            get => _canEnrol; set => SetProperty(ref _canEnrol, value);
        }

        public EnrolmentViewModel(EnrolmentInfo enrolmentInfo, IDeviceService deviceService, IBiometricRepo biometricRepo, IWindowService windowService, NavigationStore navigationStore)
        {
            _fingerIndex = 0;

            _deviceService = deviceService;
            _biometricRepo = biometricRepo;
            _windowService = windowService;
            _navigationStore = navigationStore;

            ConnectCommand = new ConnectToDeviceCommand(this, deviceService);
            EnrolCommand = new EnrolBiometricCommand(this, _biometricRepo, _deviceService, _windowService);
            GoBackCommand = new NavigateCommand(_navigationStore, _biometricRepo, _windowService);


            _deviceService.ImageProduced += OnImageProduced;
            BiometricClicked += OnBiometricClicked;

            PopulateBiometrics(enrolmentInfo.Biometrics);
        }

        public void ClearFingerprints()
        {
            _fingerIndex = 0;
            Fingerprint1 = null;
            Fingerprint2 = null;
            Fingerprint3 = null;
            Quality = 0;
        }

        public void PopulateBiometrics(IEnumerable<Biometric> biometrics)
        {
            // initialise right and left with empty list of biometrics
            RightHand = Enumerable.Range(1, 5).Select(n => new BiometricItemViewModel((BiometricEnum)n, BiometricClicked)).ToList();
            LeftHand = Enumerable.Range(6, 5).Select(n => new BiometricItemViewModel((BiometricEnum)n, BiometricClicked)).ToList();
            // fill in what the user has already enrolled
            biometrics = biometrics.OrderBy(b => b.BodyPart);

            foreach (var biometric in biometrics)
            {
                int index = (int)biometric.BodyPart - 1;

                if (index < 5)
                {
                    RightHand[index] = new BiometricItemViewModel(biometric, BiometricClicked);
                    continue;
                }

                index -= 5;
                LeftHand[index] = new BiometricItemViewModel(biometric, BiometricClicked);
            }
            OnPropertyChanged(nameof(RightHand));
            OnPropertyChanged(nameof(LeftHand));
            CanEnrol = false;
        }

        
        private void OnImageProduced(object? sender, BiometricImageEventArgs imageEvent)
        {
                switch (_fingerIndex)
                {
                    case 0:
                        Fingerprint1 = imageEvent.Image;
                        break;
                    case 1:
                        Fingerprint2 = imageEvent.Image;
                        break;
                    case 2:
                        Fingerprint3 = imageEvent.Image;
                        break;
                }
                _fingerIndex++;

            DoEvents();
            //MessageBox.Show("a");
        }

        private void OnBiometricClicked(object sender, BiometricClickedEventArgs clickedEvent)
        {
            BiometricEnum clickedBodyPart = clickedEvent.BodyPart;
            bool isChecked = clickedEvent.IsChecked;
            bool isEnrolled = clickedEvent.IsEnrolled;

            // a body part can only be clicked if device is connected
            // and one can only enrol if a body part is clicked
            // an already selected body part is set to unchecked if a new one is checked - this triggers this click event
            // in that case the eventArgs will be unchecked, but one of the biometrics will be checked - CanEnrol must still be true
            CanEnrol = isChecked ? isChecked : !(RightHand.All(f => !f.IsSelected) && LeftHand.All(f => !f.IsSelected));

            if (!isChecked)
            {
                return;
            }

            // body part has been checked - updated selected
            SelectedBiometric = (clickedBodyPart, isEnrolled);

            // if a body part has been checked
            // de-select any other body parts 
            foreach (var f in RightHand)
            {
                if (f.BodyPart != clickedBodyPart && f.IsSelected)
                {
                    f.IsSelected = false;
                }
            }

            foreach (var f in LeftHand)
            {
                if (f.BodyPart != clickedBodyPart && f.IsSelected)
                {
                    f.IsSelected = false;
                }
            }
        }


        public static void DoEvents()
        {
            var frame = new DispatcherFrame();
            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background,
                new DispatcherOperationCallback(
                    delegate (object f)
                    {
                        ((DispatcherFrame)f).Continue = false;
                        return null;
                    }), frame);
            Dispatcher.PushFrame(frame);
        }
    }
}
