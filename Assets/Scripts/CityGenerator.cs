using UnityEngine;

public class CityGenerator : MonoBehaviour
{
    public int cityWidth = 10;
    public int cityLength = 10;
    public int buildingMinHeight = 5;
    public int buildingMaxHeight = 20;
    public float roadWidth = 4f;
    public Material roadMaterial;
    public Material buildingMaterial;
    public Material sidewalkMaterial;

    void Start()
    {
        GenerateCity();
    }

    void GenerateCity()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.transform.localScale = new Vector3(cityWidth * 2, 1, cityLength * 2);
        ground.GetComponent<Renderer>().material.color = Color.gray;

        for (int x = 0; x < cityWidth; x++)
        {
            for (int z = 0; z < cityLength; z++)
            {
                GameObject block = new GameObject("Block " + x + "-" + z);
                block.transform.parent = transform;
                block.transform.position = new Vector3(x * (10 + roadWidth), 0, z * (10 + roadWidth));

                GameObject road = GameObject.CreatePrimitive(PrimitiveType.Plane);
                road.transform.parent = block.transform;
                road.transform.localScale = new Vector3(1.0f + roadWidth / 10, 1, 1.0f + roadWidth / 10);
                road.transform.position = block.transform.position;
                if(roadMaterial != null) road.GetComponent<Renderer>().material = roadMaterial;
                else road.GetComponent<Renderer>().material.color = Color.black;

                GameObject sidewalk = GameObject.CreatePrimitive(PrimitiveType.Cube);
                sidewalk.transform.parent = block.transform;
                sidewalk.transform.localScale = new Vector3(10, 0.2f, 10);
                sidewalk.transform.position = new Vector3(block.transform.position.x, 0.1f, block.transform.position.z);
                if(sidewalkMaterial != null) sidewalk.GetComponent<Renderer>().material = sidewalkMaterial;
                else sidewalk.GetComponent<Renderer>().material.color = Color.gray;

                GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
                building.transform.parent = block.transform;
                float buildingHeight = Random.Range(buildingMinHeight, buildingMaxHeight);
                building.transform.localScale = new Vector3(Random.Range(5,9), buildingHeight, Random.Range(5,9));
                building.transform.position = new Vector3(block.transform.position.x, buildingHeight / 2, block.transform.position.z);
                if(buildingMaterial != null) building.GetComponent<Renderer>().material = buildingMaterial;
                else building.GetComponent<Renderer>().material.color = Color.blue;
            }
        }
    }
}
