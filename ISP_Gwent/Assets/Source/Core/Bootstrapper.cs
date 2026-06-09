using Cards.Factory;
using Core.Pool;
using System.Collections.Generic;
using UnityEngine;

namespace Core
{
    public class Bootstrapper : MonoBehaviour
    {
        [SerializeField] private List<CardData> cards;

        private CardPool _cardPool;
        private SpecialAbilityFactory _specialAbilityFactory;
        private CardFactory _cardFactory;

        private void Awake()
        {
            _specialAbilityFactory = new SpecialAbilityFactory();

            _cardFactory = new CardFactory(_specialAbilityFactory);

            _cardPool = new CardPool(_cardFactory, cards);

            _cardPool.Init();

            for (int i = 0; i < _cardPool.Count; i++)
            {
                _cardPool.GetCard(i).Apply();
            }
        }
    }
}