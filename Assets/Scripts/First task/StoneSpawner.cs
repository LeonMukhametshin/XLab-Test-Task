using UnityEngine;

public class StoneSpawner : MonoBehaviour
{
    [SerializeField] private StonePool _stonePool;
    [SerializeField] private LayerMask _hillLayerMask;
    [SerializeField] private float _spawnRadius = 20f;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            SpawnStoneOverNearestHill();
        }
    }

    private void SpawnStoneOverNearestHill()
    {
        if (TryFindNearestHill(out Vector3 hillTop))
        {
            GameObject stone = _stonePool.GetStone(hillTop);
            stone.GetComponent<FallingStone>().DropStone(hillTop);
        }
    }

    private bool TryFindNearestHill(out Vector3 spawnPosition)
    {
        spawnPosition = Vector3.zero;

        Collider[] hills = Physics.OverlapSphere(transform.position, _spawnRadius, _hillLayerMask);
        if (hills.Length == 0) return false;

        Collider nearestHill = null;
        float minDistance = float.MaxValue;

        foreach (var hill in hills)
        {
            float distance = Vector3.Distance(transform.position, hill.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestHill = hill;
            }
        }

        if (nearestHill == null) return false;

        RaycastHit hit;
        Vector3 hillTop = nearestHill.bounds.max;
        Vector3 rayStart = hillTop + Vector3.up * 50f; 

        if (Physics.Raycast(rayStart, Vector3.down, out hit, 100f, _hillLayerMask))
        {
            spawnPosition = hit.point + Vector3.up * 0.5f; 
            return true;
        }

        spawnPosition = nearestHill.bounds.center + Vector3.up * nearestHill.bounds.extents.y;
        return true;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _spawnRadius);
    }
}
