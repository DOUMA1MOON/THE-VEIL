using System;
using System.Collections.Generic;

namespace Game.UI.MobileControls
{
    public sealed record MobileControlButton(
        MobileControlAction Action,
        string LocalizationKey,
        bool VisibleByDefault = true);

    public sealed class MobileControlLayout
    {
        public IReadOnlyList<MobileControlButton> Buttons { get; } =
            new List<MobileControlButton>
            {
                new(MobileControlAction.Sprint, "ui.controls.sprint"),
                new(MobileControlAction.Crouch, "ui.controls.crouch"),
                new(MobileControlAction.Jump, "ui.controls.jump"),
                new(MobileControlAction.Attack, "ui.controls.attack"),
                new(MobileControlAction.Aim, "ui.controls.aim"),
                new(MobileControlAction.Reload, "ui.controls.reload"),
                new(MobileControlAction.Interact, "ui.controls.interact"),
                new(MobileControlAction.Inventory, "ui.controls.inventory"),
                new(MobileControlAction.QuestLog, "ui.controls.quests"),
                new(MobileControlAction.Map, "ui.controls.map"),
                new(MobileControlAction.Pause, "ui.controls.pause")
            };

        public string MovementJoystickLocalizationKey => "ui.controls.movement";
        public string CameraJoystickLocalizationKey => "ui.controls.camera";

        public float JoystickDeadZone { get; init; } = 0.12f;
        public float LookSensitivity { get; init; } = 1.0f;
        public bool HoldToSprint { get; init; } = true;
    }
}
