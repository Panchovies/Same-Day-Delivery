using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikeTransform : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        Vector3[] vertices = mesh.vertices;
        Vector3[] normals = mesh.normals;
        Bounds bounds = mesh.bounds;
        Vector3 center = bounds.center;
        float height = bounds.size.y;
        float rad = bounds.size.x / 2;
        float normaly = (rad / height);

        for (var i = 0; i < vertices.Length; i++)
        {
            if (vertices[i].y > center.y)
            {
                vertices[i] = new Vector3(0, vertices[i].y, 0);
            }
        }

        for (var i = 0; i < normals.Length; i++)
        {
            if (normals[i].y != 1 && normals[i].y != -1){
                normals[i] = (new Vector3(normals[i].x, normaly, normals[i].z)).normalized;
            }
        }

        mesh.vertices = vertices;
        mesh.normals = normals;
    }
}
