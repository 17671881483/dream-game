using UnityEngine;

namespace CultivationGame.Presentation
{
    public sealed class WorldInteractionPoint : MonoBehaviour
    {
        [SerializeField] private string displayName = "交互点";
        [SerializeField] private WorldInteractionAction action = WorldInteractionAction.Message;
        [SerializeField] private string targetAreaId = string.Empty;
        [SerializeField] private string message = string.Empty;
        [SerializeField] private float radius = 0.85f;

        public string DisplayName => displayName;
        public WorldInteractionAction Action => action;
        public string TargetAreaId => targetAreaId;
        public string Message => message;
        public float Radius => radius;
    }
}
