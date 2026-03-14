using UnityEngine;
using System.Collections.Generic;

public class LevelUpManager : MonoBehaviour
{
    public GameObject cardPrefab;
    public Transform cardParent;
    public List<CardData> allCards;
    public PlayerStats player;

    private List<GameObject> currentCards = new List<GameObject>();

    public void ShowCards()
    {
        Time.timeScale = 0f; // 게임 정지

        foreach (var card in currentCards)
            Destroy(card);
        currentCards.Clear();

        List<CardData> randomCards = new List<CardData>();
        while (randomCards.Count < 2)
        {
            CardData candidate = allCards[Random.Range(0, allCards.Count)];
            if (!randomCards.Contains(candidate))
                randomCards.Add(candidate);
        }

        foreach (var data in randomCards)
        {
            GameObject cardObj = Instantiate(cardPrefab, cardParent);
            CardUI ui = cardObj.GetComponent<CardUI>();
            ui.Setup(data, player, this);
            currentCards.Add(cardObj);
        }
    }

    public void OnCardSelected()
    {
        foreach (var card in currentCards)
            Destroy(card);
        currentCards.Clear();

        Time.timeScale = 1f; // 게임 재개
    }
}