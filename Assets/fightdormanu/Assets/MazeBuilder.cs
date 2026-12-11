using System.Collections.Generic;
using UnityEngine;

public class MazeBuilder : MonoBehaviour
{
    [Header("Scene References")]
    public Transform startRoom;
    public string playerTag = "Player";

    [Header("Maze")]
    [Min(11)] public int width = 41;
    [Min(11)] public int height = 41;
    [Min(0.5f)] public float cellSize = 2f;
    [Min(0.1f)] public float wallThickness = 0.45f;
    [Min(1)] public int extraCarvePasses = 18;
    public bool generateOnStart = true;

    [Header("Look")]
    public Color floorColor = new Color(0.08f, 0.08f, 0.1f, 1f);
    public Color wallColor = new Color(0.18f, 0.18f, 0.22f, 1f);
    public Color startRoomColor = new Color(0.13f, 0.13f, 0.17f, 1f);
    public Color accentWallColor = new Color(0.24f, 0.14f, 0.18f, 1f);
    public Color lightColor = new Color(1f, 0.95f, 0.75f, 1f);

    [Header("Monster")]
    public Sprite monsterSprite;
    public RuntimeAnimatorController monsterAnimator;
    public float monsterScale = 3f;
    public float monsterSpeed = 3.5f;
    public float monsterPathUpdateInterval = 0.35f;
    public Vector2 monsterColliderSize = new Vector2(0.8f, 0.8f);
    public int monsterDamage = 100;
    public string loseSceneName = "Lose";

    [Header("Flashing Lights")]
    public int flashingLightCount = 50;
    public float minLightIntensity = 0.15f;
    public float maxLightIntensity = 1.1f;
    public float minFlashInterval = 0.06f;
    public float maxFlashInterval = 0.7f;
    public float lightScaleMin = 0.8f;
    public float lightScaleMax = 2.2f;

    private readonly HashSet<Vector2Int> carved = new HashSet<Vector2Int>();
    private readonly HashSet<Vector2Int> startRoomCells = new HashSet<Vector2Int>();
    private readonly List<GameObject> spawned = new List<GameObject>();
    private Transform mazeRoot;
    private Transform lightsRoot;
    private MazeChaser monster;
    private int minX;
    private int maxX;
    private int minY;
    private int maxY;
    private static Sprite whiteSprite;

    private static readonly Vector2Int[] Dirs =
    {
        Vector2Int.up,
        Vector2Int.right,
        Vector2Int.down,
        Vector2Int.left
    };

    private void Start()
    {
        if (generateOnStart)
            Build();
    }

    [ContextMenu("Build Maze")]
    public void Build()
    {
        ClearSpawned();
        carved.Clear();
        startRoomCells.Clear();

        if (width % 2 == 0) width++;
        if (height % 2 == 0) height++;

        minX = -(width / 2);
        maxX = width / 2;
        minY = -(height / 2);
        maxY = height / 2;

        mazeRoot = new GameObject("MazeRoot").transform;
        mazeRoot.SetParent(transform, false);
        lightsRoot = new GameObject("FlashingLights").transform;
        lightsRoot.SetParent(transform, false);

        BuildStartRoom();
        CarveMaze();
        AddExtraConnections();
        SpawnVisuals();
        SpawnMonster();
    }

    private void Update()
    {
        if (mazeRoot == null) return;

        GameObject player = FindPlayer();
        if (player == null) return;

        Vector2Int playerCell = WorldToCell(player.transform.position);
        int margin = 4;
        bool expanded = false;

        if (playerCell.x >= maxX - margin) { Expand(Vector2Int.right); expanded = true; }
        else if (playerCell.x <= minX + margin) { Expand(Vector2Int.left); expanded = true; }
        else if (playerCell.y >= maxY - margin) { Expand(Vector2Int.up); expanded = true; }
        else if (playerCell.y <= minY + margin) { Expand(Vector2Int.down); expanded = true; }

        if (expanded)
        {
            RebuildVisuals();
        }
    }

    private void BuildStartRoom()
    {
        // Fixed 5x5 room centered at origin with 4 exits. This never changes.
        for (int x = -2; x <= 2; x++)
        {
            for (int y = -2; y <= 2; y++)
            {
                MarkCarved(new Vector2Int(x, y), true);
            }
        }

        // Four exits (openings) leading out of the room.
        MarkCarved(new Vector2Int(0, 3), true);
        MarkCarved(new Vector2Int(0, 4), true);
        MarkCarved(new Vector2Int(0, -3), true);
        MarkCarved(new Vector2Int(0, -4), true);
        MarkCarved(new Vector2Int(3, 0), true);
        MarkCarved(new Vector2Int(4, 0), true);
        MarkCarved(new Vector2Int(-3, 0), true);
        MarkCarved(new Vector2Int(-4, 0), true);
    }

    private void MarkCarved(Vector2Int cell, bool isStartRoom)
    {
        carved.Add(cell);
        if (isStartRoom) startRoomCells.Add(cell);
    }

    private void CarveMaze()
    {
        // Seed maze generation from the four room exits.
        List<Vector2Int> seeds = new List<Vector2Int>
        {
            new Vector2Int(0, 4),
            new Vector2Int(0, -4),
            new Vector2Int(4, 0),
            new Vector2Int(-4, 0)
        };

        for (int i = 0; i < seeds.Count; i++)
            CarveFrom(seeds[i]);
    }

    private void CarveFrom(Vector2Int start)
    {
        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        if (!IsInsideBounds(start)) return;
        if (!carved.Contains(start)) MarkCarved(start, false);
        stack.Push(start);

        while (stack.Count > 0)
        {
            Vector2Int current = stack.Peek();
            List<Vector2Int> neighbors = GetUncarvedNeighbors(current, 2);
            if (neighbors.Count == 0)
            {
                stack.Pop();
                continue;
            }

            Vector2Int next = neighbors[Random.Range(0, neighbors.Count)];
            Vector2Int between = current + new Vector2Int((next.x - current.x) / 2, (next.y - current.y) / 2);
            MarkCarved(between, false);
            MarkCarved(next, false);
            stack.Push(next);
        }
    }

    private List<Vector2Int> GetUncarvedNeighbors(Vector2Int cell, int step)
    {
        List<Vector2Int> result = new List<Vector2Int>(4);
        for (int i = 0; i < Dirs.Length; i++)
        {
            Vector2Int next = cell + Dirs[i] * step;
            if (!IsInsideBounds(next)) continue;
            if (carved.Contains(next)) continue;
            result.Add(next);
        }
        return result;
    }

    private bool IsInsideBounds(Vector2Int cell)
    {
        return cell.x >= minX && cell.x <= maxX && cell.y >= minY && cell.y <= maxY;
    }

    private void AddExtraConnections()
    {
        // Add a few loops/details so the maze feels less like a perfect tree.
        int tries = extraCarvePasses * Mathf.Max(1, (width + height) / 8);
        for (int i = 0; i < tries; i++)
        {
            int x = Random.Range(minX + 1, maxX);
            int y = Random.Range(minY + 1, maxY);
            Vector2Int cell = new Vector2Int(x, y);
            if (carved.Contains(cell) || startRoomCells.Contains(cell)) continue;

            int carvedNeighbors = CountCarvedNeighbors(cell);
            if (carvedNeighbors >= 2 && carvedNeighbors <= 3)
                MarkCarved(cell, false);
        }
    }

    private int CountCarvedNeighbors(Vector2Int cell)
    {
        int count = 0;
        for (int i = 0; i < Dirs.Length; i++)
        {
            if (carved.Contains(cell + Dirs[i])) count++;
        }
        return count;
    }

    private void Expand(Vector2Int direction)
    {
        int grow = Mathf.Max(10, (width + height) / 6);
        if (grow % 2 != 0) grow++;

        List<Vector2Int> connectors = new List<Vector2Int>();

        if (direction == Vector2Int.right)
        {
            int oldMaxX = maxX;
            maxX += grow;
            for (int y = minY; y <= maxY; y++)
            {
                Vector2Int edge = new Vector2Int(oldMaxX, y);
                if (carved.Contains(edge)) connectors.Add(edge);
            }
            FillNewArea(oldMaxX + 1, maxX, minY, maxY);
        }
        else if (direction == Vector2Int.left)
        {
            int oldMinX = minX;
            minX -= grow;
            for (int y = minY; y <= maxY; y++)
            {
                Vector2Int edge = new Vector2Int(oldMinX, y);
                if (carved.Contains(edge)) connectors.Add(edge);
            }
            FillNewArea(minX, oldMinX - 1, minY, maxY);
        }
        else if (direction == Vector2Int.up)
        {
            int oldMaxY = maxY;
            maxY += grow;
            for (int x = minX; x <= maxX; x++)
            {
                Vector2Int edge = new Vector2Int(x, oldMaxY);
                if (carved.Contains(edge)) connectors.Add(edge);
            }
            FillNewArea(minX, maxX, oldMaxY + 1, maxY);
        }
        else if (direction == Vector2Int.down)
        {
            int oldMinY = minY;
            minY -= grow;
            for (int x = minX; x <= maxX; x++)
            {
                Vector2Int edge = new Vector2Int(x, oldMinY);
                if (carved.Contains(edge)) connectors.Add(edge);
            }
            FillNewArea(minX, maxX, minY, oldMinY - 1);
        }

        // Ensure at least some connections from existing maze into the new area.
        if (connectors.Count == 0)
        {
            connectors.Add(new Vector2Int(Mathf.Clamp(0, minX, maxX), Mathf.Clamp(0, minY, maxY)));
            if (!carved.Contains(connectors[0])) MarkCarved(connectors[0], false);
        }

        int connectionCount = Mathf.Clamp(connectors.Count / 6, 2, 8);
        for (int i = 0; i < connectionCount; i++)
        {
            Vector2Int connector = connectors[Random.Range(0, connectors.Count)];
            Vector2Int into = connector + direction;
            Vector2Int into2 = connector + direction * 2;
            if (IsInsideBounds(into)) MarkCarved(into, false);
            if (IsInsideBounds(into2))
            {
                MarkCarved(into2, false);
                CarveFrom(into2);
            }
        }

        // Also carve from a few random existing edge cells for variety.
        for (int i = 0; i < 4; i++)
        {
            Vector2Int connector = connectors[Random.Range(0, connectors.Count)];
            Vector2Int into2 = connector + direction * 2;
            if (IsInsideBounds(into2))
            {
                if (!carved.Contains(into2)) MarkCarved(into2, false);
                CarveFrom(into2);
            }
        }

        AddExtraConnections();
    }

    private void FillNewArea(int xMin, int xMax, int yMin, int yMax)
    {
        // New area starts uncarved; connections + DFS carving will extend the maze into it.
    }

    private void SpawnVisuals()
    {
        wallKeys.Clear();
        foreach (Vector2Int cell in carved)
        {
            SpawnFloor(cell);
            SpawnWallsAround(cell);
        }

        SpawnLights();
    }

    private void RebuildVisuals()
    {
        ClearSpawnedVisuals();
        SpawnVisuals();
        if (monster != null) monster.SetMaze(carved, minX, maxX, minY, maxY);
    }

    private void SpawnFloor(Vector2Int cell)
    {
        bool isStart = startRoomCells.Contains(cell);
        Color color = isStart ? startRoomColor : floorColor;
        CreateSprite("Floor_" + cell.x + "_" + cell.y, mazeRoot, CellToWorld(cell), new Vector3(cellSize, cellSize, 1f), color, -10);
    }

    private void SpawnWallsAround(Vector2Int cell)
    {
        for (int i = 0; i < Dirs.Length; i++)
        {
            Vector2Int dir = Dirs[i];
            Vector2Int neighbor = cell + dir;
            if (carved.Contains(neighbor)) continue;

            Vector3 center = CellToWorld(cell) + new Vector3(dir.x * (cellSize * 0.5f), dir.y * (cellSize * 0.5f), 0f);
            Vector3 scale = (dir.x != 0)
                ? new Vector3(wallThickness, cellSize + wallThickness, 1f)
                : new Vector3(cellSize + wallThickness, wallThickness, 1f);

            string key = "Wall_" + cell.x + "_" + cell.y + "_" + dir.x + "_" + dir.y;
            if (wallKeys.Contains(key)) continue;
            wallKeys.Add(key);

            bool accent = ((cell.x + cell.y) % 7 == 0);
            GameObject wall = CreateSprite(key, mazeRoot, center, scale, accent ? accentWallColor : wallColor, -5);
            BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
            col.isTrigger = false;
        }
    }

    private readonly HashSet<string> wallKeys = new HashSet<string>();

    private void SpawnLights()
    {
        List<Vector2Int> cells = new List<Vector2Int>(carved);
        if (cells.Count == 0) return;

        int count = Mathf.Clamp(flashingLightCount, 0, 300);
        for (int i = 0; i < count; i++)
        {
            Vector2Int cell = cells[Random.Range(0, cells.Count)];
            Vector3 pos = CellToWorld(cell) + new Vector3(Random.Range(-cellSize * 0.35f, cellSize * 0.35f), Random.Range(-cellSize * 0.35f, cellSize * 0.35f), 0f);
            float size = Random.Range(lightScaleMin, lightScaleMax);
            float alpha = Random.Range(minLightIntensity, maxLightIntensity);
            Color c = new Color(lightColor.r, lightColor.g, lightColor.b, alpha);
            GameObject lightObj = CreateSprite("FlashLight_" + i, lightsRoot, pos, new Vector3(size, size, 1f), c, -2);
            FlashingLight fl = lightObj.AddComponent<FlashingLight>();
            fl.minAlpha = Mathf.Clamp01(minLightIntensity * 0.3f);
            fl.maxAlpha = Mathf.Clamp01(maxLightIntensity);
            fl.minInterval = minFlashInterval;
            fl.maxInterval = maxFlashInterval;
            fl.minScale = size * 0.75f;
            fl.maxScale = size * 1.15f;
            fl.colorA = new Color(lightColor.r, lightColor.g, lightColor.b, 1f);
            fl.colorB = new Color(1f, 0.35f, 0.2f, 1f);
        }
    }

    private void SpawnMonster()
    {
        GameObject player = FindPlayer();
        Vector2Int spawnCell = FindMonsterSpawnCell(player);
        Vector3 spawnPos = CellToWorld(spawnCell);

        GameObject go = new GameObject("MazeMonster");
        go.transform.SetParent(transform, false);
        go.transform.position = spawnPos;
        go.transform.localScale = Vector3.one * Mathf.Max(0.1f, monsterScale);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = monsterSprite;
        sr.sortingOrder = 20;
        sr.color = Color.white;

        if (monsterAnimator != null)
        {
            Animator animator = go.AddComponent<Animator>();
            animator.runtimeAnimatorController = monsterAnimator;
        }

        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = monsterColliderSize;

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        SceneSwitchOnTouch kill = go.AddComponent<SceneSwitchOnTouch>();
        kill.sceneToLoad = string.IsNullOrEmpty(loseSceneName) ? "Lose" : loseSceneName;
        kill.damagePerHit = Mathf.Max(1, monsterDamage);
        kill.easyMode = false;

        monster = go.AddComponent<MazeChaser>();
        monster.Initialize(this, playerTag, monsterSpeed, monsterPathUpdateInterval);
        monster.SetMaze(carved, minX, maxX, minY, maxY);
    }

    private Vector2Int FindMonsterSpawnCell(GameObject player)
    {
        Vector2Int playerCell = player != null ? WorldToCell(player.transform.position) : Vector2Int.zero;
        Vector2Int best = new Vector2Int(maxX - 1, maxY - 1);
        float bestDist = -1f;

        foreach (Vector2Int cell in carved)
        {
            if (startRoomCells.Contains(cell)) continue;
            float dist = Vector2Int.Distance(cell, playerCell);
            if (dist > bestDist)
            {
                bestDist = dist;
                best = cell;
            }
        }

        if (bestDist < 6f)
        {
            // fallback: far corner
            for (int x = maxX; x >= minX; x--)
            {
                for (int y = maxY; y >= minY; y--)
                {
                    Vector2Int c = new Vector2Int(x, y);
                    if (carved.Contains(c) && !startRoomCells.Contains(c)) return c;
                }
            }
        }

        return best;
    }

    private void ClearSpawned()
    {
        for (int i = 0; i < spawned.Count; i++)
        {
            if (spawned[i] != null) Destroy(spawned[i]);
        }
        spawned.Clear();
        wallKeys.Clear();

        if (mazeRoot != null) Destroy(mazeRoot.gameObject);
        if (lightsRoot != null) Destroy(lightsRoot.gameObject);
        if (monster != null) Destroy(monster.gameObject);
        monster = null;
    }

    private void ClearSpawnedVisuals()
    {
        // Destroy maze root children by recreating roots
        if (mazeRoot != null) Destroy(mazeRoot.gameObject);
        if (lightsRoot != null) Destroy(lightsRoot.gameObject);
        wallKeys.Clear();

        mazeRoot = new GameObject("MazeRoot").transform;
        mazeRoot.SetParent(transform, false);
        lightsRoot = new GameObject("FlashingLights").transform;
        lightsRoot.SetParent(transform, false);
    }

    private GameObject FindPlayer()
    {
        if (string.IsNullOrEmpty(playerTag)) return null;
        try
        {
            return GameObject.FindGameObjectWithTag(playerTag);
        }
        catch
        {
            return null;
        }
    }

    public Vector3 CellToWorld(Vector2Int cell)
    {
        Vector3 origin = GetStartPosition();
        return origin + new Vector3(cell.x * cellSize, cell.y * cellSize, 0f);
    }

    public Vector2Int WorldToCell(Vector3 world)
    {
        Vector3 local = world - GetStartPosition();
        return new Vector2Int(Mathf.RoundToInt(local.x / cellSize), Mathf.RoundToInt(local.y / cellSize));
    }

    private Vector3 GetStartPosition()
    {
        return startRoom != null ? startRoom.position : transform.position;
    }

    private static Sprite GetWhiteSprite()
    {
        if (whiteSprite != null) return whiteSprite;
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.name = "MazeWhite";
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] cols = { Color.white, Color.white, Color.white, Color.white };
        tex.SetPixels(cols);
        tex.Apply();
        whiteSprite = Sprite.Create(tex, new Rect(0f, 0f, 2f, 2f), new Vector2(0.5f, 0.5f), 2f);
        whiteSprite.name = "MazeWhiteSprite";
        return whiteSprite;
    }

    private static GameObject CreateSprite(string name, Transform parent, Vector3 position, Vector3 scale, Color color, int sortingOrder)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = position;
        go.transform.localScale = scale;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = GetWhiteSprite();
        sr.color = color;
        sr.sortingOrder = sortingOrder;
        return go;
    }

    public bool IsCarved(Vector2Int cell)
    {
        return carved.Contains(cell);
    }
}
