using UnityEngine;
using System;

public class Level : MonoBehaviour
{
    [SerializeField] int num_rows = 1;
    [SerializeField] int num_cols = 1;
    [SerializeField] float cell_length = 1f;
    [SerializeField] float cell_width = 1f;
    [SerializeField] GameObject default_tile;
    [SerializeField] float x_spacing = 0.1f;
    [SerializeField] float y_spacing = 0.1f;
    GameObject[,] grid;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        grid = new GameObject[num_rows, num_cols]; // Initilize Grid
        for (int i = 0; i < num_rows; i++) {
            for (int j = 0; j < num_cols; j++) {
                populate(default_tile, i, j);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void populate(GameObject tileObj, int row, int col)
    {
        // Instantiates a new tile at (row, col) in grid.
        if (row >= num_rows || row < 0) {
            throw new ArgumentOutOfRangeException("row", "Row must be between 0 and num_rows - 1.");
        }
        if (col >= num_cols || col < 0) {
            throw new ArgumentOutOfRangeException("col", "Col must be between 0 and num_cols - 1.");
        }
        grid[row, col] = Instantiate(tileObj);
        grid[row, col].transform.position = new Vector3(col * (cell_width + x_spacing)+ cell_width/2, row * (cell_length + y_spacing) + cell_length/2, 0f);
        MeshRenderer m = grid[row, col].GetComponent<MeshRenderer>();
        if (m != null)
        {
            Vector3 size = m.bounds.size;
            // Set the size to the cell size
            grid[row, col].transform.localScale = new Vector3(cell_width, cell_length, 0f);
        }
    }


}





