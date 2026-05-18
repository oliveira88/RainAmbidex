using ImprovedInput;
using UnityEngine;
using Menu.Remix.MixedUI.ValueTypes;
using Menu.Remix.MixedUI;
namespace RainAmbidex
{
    public static class InputConfig
    {
        public static PlayerKeybind RightHandThrowKey { get; private set; } = PlayerKeybind.Register("oliveira88.dualthrowing:rightthrow", "Dual Throwing", "Throw Right Hand", KeyCode.CapsLock, KeyCode.JoystickButton3);

        public static void Register()
        {
            RightHandThrowKey.Description = "Throw Right Hand";
        }

        public static void Unregister()
        {
            RightHandThrowKey = null;
        }
    }
}