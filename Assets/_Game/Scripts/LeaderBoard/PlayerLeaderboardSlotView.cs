using UnityEngine;

namespace OverMobile.Leaderboard
{
    public sealed class PlayerLeaderboardSlotView : MonoBehaviour
    {
        [SerializeField] private RectTransform _slot;
        [SerializeField] private RectTransform _playerItem;
        [SerializeField] private LeaderboardItemView _itemView;

        public RectTransform Slot => _slot;
        public RectTransform PlayerItem => _playerItem;

        public void Render(LeaderboardEntryData data) 
            => _itemView.Render(data);

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_slot == null)
                Debug.LogError("Player slot is not assigned.", this);

            if (_playerItem == null)
                Debug.LogError("Player item is not assigned.", this);

            if (_itemView == null)
                Debug.LogError("Leaderboard item view is not assigned.", this);

            if (_slot != null && _playerItem != null && _playerItem.IsChildOf(_slot) == false)
            {
                Debug.LogError(
                    "PlayerItem must initially be a child of PlayerSlot.",
                    this);
            }
        }
#endif
    }
}