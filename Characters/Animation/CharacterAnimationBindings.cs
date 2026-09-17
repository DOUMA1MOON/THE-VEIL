using System.Collections.Generic;

namespace Game.Characters.Animation
{
    // Optional resource IDs; missing assets are valid until an animation provider is connected.
    public sealed class CharacterAnimationBindings
    {
        private readonly Dictionary<AnimationSlot, string?> _resources = new();

        public void Set(AnimationSlot slot, string? resourceId) => _resources[slot] = resourceId;

        public bool TryGet(AnimationSlot slot, out string? resourceId) =>
            _resources.TryGetValue(slot, out resourceId);
    }
}
