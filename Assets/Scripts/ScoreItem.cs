using UnityEngine;
using UnityEngine.UIElements;

namespace Zoomies
{
    [UxmlElement]
    public partial class ScoreItem: VisualElement
    {
        private Label nameLabel => this.Q<Label>("NameLabel");
        private Label rankingLabel => this.Q<Label>("RankingLabel");
        private Label scoreLabel => this.Q<Label>("ScoreValue");

        public ScoreItem() {}

        public ScoreItem(string name, int score, int ranking)
        {
            var asset = Resources.Load<VisualTreeAsset>("score");
            asset.CloneTree(this);

            nameLabel.text = name;
            scoreLabel.text = score.ToString();
            rankingLabel.text = "#" + ranking.ToString();
        }
    }
}