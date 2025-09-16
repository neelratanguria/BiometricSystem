using BiometricEnroller.Enums;
using BiometricEnroller.Events;
using BiometricEnroller.Models;
using Demo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace BiometricEnroller.ViewModels
{
    public class BiometricItemViewModel : ViewModelBase
    {
        private Biometric _biometric;
        private string _bodyPartDescription;
        private bool _isSelected;
        private EventHandler<BiometricClickedEventArgs> _biometricClicked;

        public  BiometricEnum BodyPart { get; set; }
        public bool IsEnrolled => _biometric?.Signature != null;

        public string BodyPartDescription => _bodyPartDescription;

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                SetProperty(ref _isSelected, value);
                _biometricClicked?.Invoke(this, new BiometricClickedEventArgs(BodyPart, value, IsEnrolled));
            }
        }

        public string QualityStr { get; set; }

        public BiometricItemViewModel(BiometricEnum bodyPart, EventHandler<BiometricClickedEventArgs> biometricClicked)
        {
            BodyPart = bodyPart;
            _bodyPartDescription = GetBodyPartName(bodyPart);
            _biometricClicked = biometricClicked;
        }

        public BiometricItemViewModel(Biometric biometric, EventHandler<BiometricClickedEventArgs> biometricClicked)
        {
            _biometric = biometric;
            BodyPart = biometric.BodyPart;
            _bodyPartDescription = GetBodyPartName(biometric.BodyPart);
            _biometricClicked = biometricClicked;
            QualityStr = $"Quality: {FPutils.FPModule_GetQuality(Convert.FromBase64String(biometric.Signature))}%";
        }

        private string GetBodyPartName(BiometricEnum bodyPart)
        {
            return bodyPart switch
            {
                BiometricEnum.f1 => "Thumb",
                BiometricEnum.f2 => "Index",
                BiometricEnum.f3 => "Middle",
                BiometricEnum.f4 => "Ring",
                BiometricEnum.f5 => "Little",
                BiometricEnum.f6 => "Little",
                BiometricEnum.f7 => "Ring",
                BiometricEnum.f8 => "Middle",
                BiometricEnum.f9 => "Index",
                BiometricEnum.f10 => "Thumb",
                _ => "Error"
            };
        }
    }
}
