using UnityEngine;
using UnityEngine.UIElements;

public class ScoreManager : MonoBehaviour
{
    private Label scoreLabel;
    private float score = 0;

    private void Start()
    {
        var UIDocument = FindObjectOfType<UIDocument>();
        scoreLabel = UIDocument.rootVisualElement.Q<Label>("ScoreLabel");
        UpdateUI();
    }

    private void OnEnable()
    {
        Fruit.OnFruitCollected += HandleFruitCollected;
    }

    private void OnDisable()
    {
        Fruit.OnFruitCollected -= HandleFruitCollected;
    }

    private void HandleFruitCollected(float value)
    {
        score += value;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreLabel != null)
            scoreLabel.text = "Score: " + score;
    }
}
