using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class Generator : MonoBehaviour
{
    [Header("Variables de uso para generador")]
    public int seed = 0; //Valor semilla
    public int rows = 25;
    public int columns = 25;
    public float cellWidth = 1.0f; //Ancho celdas
    public float cellHeight = 3.0f; //Altura celdas

    public float noiseScale = 0.25f;
    public float textureCoordScale = 1.0f; //Escala

    public Vector3[] vertex; //Vértices
    public Vector2[] texCoord; //Textura
    public Color[] colors; // Colores por vértice
    int[] index; //Triángulos
    Mesh mesh; //Nuestro modelo 3D

    [Header("Alturas y colores")]
    public float waterLevel = 0.3f;
    public float grassLevel = 0.6f;
    public float mountainLevel = 0.85f;

    public Color waterColor = new Color(0.3f, 0.6f, 1f);   // Azul claro
    public Color grassColor = Color.green;
    public Color mountainColor = new Color(0.55f, 0.27f, 0.07f); // Marrón
    public Color snowColor = Color.white;


    void Start()
    {
        mesh = new Mesh();
        MeshFilter mf = transform.GetComponent<MeshFilter>();
        mf.mesh = mesh;
        RegenerateMesh(); //Rollo del arzollo
    }

    private void RegenerateMesh()
    {
        Random.InitState(seed); //Inicio con una semilla de valores aleatorios
        float rdm = Random.Range(0, 10000f);
        float vscale = 1.0f / textureCoordScale; //Conseguimos acercar la escala

        //Generamos los vértices utilizando la posición y las coordenadas de la textura
        int vrtxCount = (rows + 1) * (columns + 1);
        vertex = new Vector3[vrtxCount];
        texCoord = new Vector2[vrtxCount];
        colors = new Color[vrtxCount]; //HACEMOS ARRAY DE VÉRTICES CON LOS COLORES

        int vrtx = 0;
        float x = 0f, y = 0f, z = 0f; //Posiciones
        for (int i = 0; i <= rows; i++)
        {
            x = 0f; //Para que se vuelva a reiniciar
            for (int j = 0; j <= columns; j++)
            {
                //Posición
                y = cellHeight * Mathf.PerlinNoise(x * noiseScale, z * noiseScale);
                float height01 = y / cellHeight; //NORMALIZAMOS LA ALTURA ENTRE [0..1]

                if (height01 < waterLevel) //DEPENDIENDO DEL RESULTADO PONEMOS UN COLOR U OTRO
                    colors[vrtx] = waterColor;
                else if (height01 < grassLevel)
                    colors[vrtx] = grassColor;
                else if (height01 < mountainLevel)
                    colors[vrtx] = mountainColor;
                else
                    colors[vrtx] = snowColor;

                vertex[vrtx] = new Vector3(x, y, z);

                //Coordenada de la textura
                texCoord[vrtx] = new Vector2(x * vscale, z * vscale);

                //Siguiente vértice
                vrtx++;
                x = x + cellWidth;
            }
            //Actualizo la z
            z += cellWidth;
        }
        //Tenemos el mallado y ahora vamos a generar los índices de los triángulos
        int indexCount = rows * columns * 2 * 3; //Filas * columnas = tenemos el número de celdas, cada celda tiene dos triángulos y cada triángulo tiene tres posiciones
        index = new int[indexCount];
        int idx = 0;
        for (int i = 0; i < rows; i++) //Filas, empieza en 0
        {
            int offset = i * (columns + 1);
            for (int j = 0; j < columns; j++)
            {
                //Obtenemos los 4 vértices que conforman la celda
                int a = offset + j;
                int b = a + columns + 1;
                int c = b + 1;
                int d = a + 1;

                //Primer triángulo
                index[idx] = a;
                index[idx + 1] = b;
                index[idx + 2] = d;

                //Segundo triángulo
                index[idx + 3] = d;
                index[idx + 4] = b;
                index[idx + 5] = c;

                //Actualizamos el índice
                idx += 6;
            }
            //Mallado
            mesh.Clear();
            mesh.vertices = vertex;
            mesh.uv = texCoord;
            mesh.triangles = index;
            mesh.colors = colors; //AÑADIMOS LOS COLORES
            mesh.RecalculateNormals();
        }
    }
}
