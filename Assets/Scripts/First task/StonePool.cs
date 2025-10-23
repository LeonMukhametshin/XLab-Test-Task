using System.Collections.Generic;
using UnityEngine;

public class StonePool : MonoBehaviour
{
    [SerializeField] private GameObject _stonePrefab;
    [SerializeField] private int _initialPoolSize = 5;

    private Queue<GameObject> _availableStones = new Queue<GameObject>();

    private void Awake()
    {
        InitializePool();
    }

    private void InitializePool()
    {
        for (int i = 0; i < _initialPoolSize; i++)
        {
            AddStoneToPool();
        }
    }

    private void AddStoneToPool()
    {
        GameObject stone = Instantiate(_stonePrefab, transform);
        stone.SetActive(false);
        _availableStones.Enqueue(stone);
    }

    public GameObject GetStone(Vector3 position)
    {
        if (_availableStones.Count == 0)
        {
            AddStoneToPool();
        }

        GameObject stone = _availableStones.Dequeue();
        stone.transform.position = position;
        stone.SetActive(true);
        return stone;
    }

    public void ReturnStone(GameObject stone)
    {
        stone.SetActive(false);
        _availableStones.Enqueue(stone);
    }
}