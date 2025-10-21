using UnityEngine;

public class ApartmentSpawner : MonoBehaviour
{
    public GameObject floorPrefab;   // Assign ApartmentFloor prefab
    public int numberOfStacks = 5;   // Number of apartments per side
    public float distanceBetween = 10f; // Z-axis spacing between apartments
    public float offsetX = 8f;       // Push apartments away from center (extra road space)
    public int minFloors = 2;        // Minimum floors
    public int maxFloors = 4;        // Maximum floors

    void Start()
    {
        SpawnApartments();
    }

    void SpawnApartments()
    {
        for (int i = 0; i < numberOfStacks; i++)
        {
            // Random height
            int floors = Random.Range(minFloors, maxFloors + 1);

            // Left side apartments
            SpawnStack(-offsetX, i * distanceBetween, floors);

            // Right side apartments
            SpawnStack(offsetX, i * distanceBetween, floors);
        }
    }

    void SpawnStack(float posX, float posZ, int floors)
    {
        for (int f = 0; f < floors; f++)
        {
            Vector3 floorPos = new Vector3(posX, f * 1f + 0.5f, posZ);
            Instantiate(floorPrefab, floorPos, Quaternion.identity);
        }
    }
}
