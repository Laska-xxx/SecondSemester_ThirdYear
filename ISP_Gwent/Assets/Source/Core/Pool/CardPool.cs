using Cards;
using Cards.Core;
using Cards.Factory;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Core.Pool
{
    public class CardPool
    {
        private List<Card> cards = new List<Card>();

        private CardFactory _cardFactory;
        private List<CardData> _cardDatas;
        

        public CardPool(CardFactory cardFactory, List<CardData> cardDatas)
        {
            _cardFactory = cardFactory;
            _cardDatas = cardDatas;
        }

        public void Init()
        {
            foreach (var data in _cardDatas)
            {
                var card = _cardFactory.Create(data);
                cards.Add(card);
                Debug.Log(card.ToString());
            }
        }

        public Card GetCard(int index) => cards[index];
        public int Count => cards.Count;
    }
}