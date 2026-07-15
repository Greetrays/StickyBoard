using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OverMobile.Leaderboard
{
    public sealed class LeaderboardItemView : MonoBehaviour
    {
        [Header("Text")]
        [SerializeField] private TMP_Text _rankText;
        [SerializeField] private TMP_Text _playerNameText;
        [SerializeField] private TMP_Text _scoreText;

        [Header("Optional visual state")]
        [SerializeField] private Image _background;
        [SerializeField] private Color _defaultColor = Color.white;
        [SerializeField] private Color _currentPlayerColor = new Color(1f, 0.8f, 0.2f);

        public void Render(LeaderboardEntryData data)
        {
            if (data == null)
            {
                Debug.LogError("Leaderboard data cannot be null.",this);

                return;
            }

            _rankText.text = data.Rank.ToString();
            _playerNameText.text = data.PlayerName;
            _scoreText.text = data.Score.ToString("N0");

            if (_background != null)
            {
                _background.color = data.IsCurrentPlayer
                    ? _currentPlayerColor
                    : _defaultColor;
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_rankText == null)
                Debug.LogError("Rank text is not assigned.", this);

            if (_playerNameText == null)
                Debug.LogError("Player name text is not assigned.", this);

            if (_scoreText == null)
                Debug.LogError("Score text is not assigned.", this);
        }
#endif
    }
}