using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnLoot : MonoBehaviour
{
    [SerializeField]
    private List<GameObject> _lootItem = new List<GameObject>();
    [SerializeField]
    [Range(1, 19)] private int _minNumber = 1;
    [SerializeField]
    [Range(2, 20)] private int _maxNumber = 2;
    [SerializeField]
    private Transform _spawnPoint;

    private bool _isCollected = false;
    public bool isSpawned = false;
    
    void Update()
    {
        if(isSpawned && !isSpawned)
        {
            isSpawned = false;
            Loot();
        }
    }

    private void Loot()
    {
        _isCollected = true;
        int number = Random.Range(_minNumber, _maxNumber);
        StartCoroutine(CreateLoot(number));
    }

    IEnumerator CreateLoot(int number)
    {
        yield return new WaitForSeconds(1f);

        for(int i = 0; i < number; i++)
        {
            GameObject loot = Instantiate(_lootItem[Random.Range(0,_lootItem.Count)]);
            loot.transform.position = _spawnPoint.position;
            yield return new WaitForSeconds(.2f);
        }
    }
}
