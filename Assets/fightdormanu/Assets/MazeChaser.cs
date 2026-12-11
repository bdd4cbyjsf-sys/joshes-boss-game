using System.Collections.Generic;
using UnityEngine;

public class MazeChaser : MonoBehaviour
{
    private MazeBuilder builder;
    private string playerTag = "Player";
    private float speed = 3.5f;
    private float repathInterval = 0.35f;
    private float repathTimer;
    private readonly List<Vector2Int> path = new List<Vector2Int>();
    private int pathIndex;
    private Transform player;
    private HashSet<Vector2Int> carved;
    private int minX, maxX, minY, maxY;

    public void Initialize(MazeBuilder mazeBuilder, string targetTag, float moveSpeed, float updateInterval)
    {
        builder = mazeBuilder;
        playerTag = targetTag;
        speed = moveSpeed;
        repathInterval = Mathf.Max(0.05f, updateInterval);
    }

    public void SetMaze(HashSet<Vector2Int> carvedCells, int minCellX, int maxCellX, int minCellY, int maxCellY)
    {
        carved = carvedCells;
        minX = minCellX;
        maxX = maxCellX;
        minY = minCellY;
        maxY = maxCellY;
        RebuildPath(true);
    }

    private void Update()
    {
        if (builder == null) return;
        if (player == null) FindPlayer();
        if (player == null) return;

        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f)
        {
            RebuildPath(false);
            repathTimer = repathInterval;
        }

        FollowPath();
    }

    private void FindPlayer()
    {
        if (string.IsNullOrEmpty(playerTag)) return;
        try
        {
            GameObject go = GameObject.FindGameObjectWithTag(playerTag);
            player = go != null ? go.transform : null;
        }
        catch
        {
            player = null;
        }
    }

    private void RebuildPath(bool force)
    {
        if (carved == null || player == null || builder == null) return;

        Vector2Int start = builder.WorldToCell(transform.position);
        Vector2Int goal = builder.WorldToCell(player.position);

        if (!carved.Contains(start)) start = FindNearestCarved(start);
        if (!carved.Contains(goal)) goal = FindNearestCarved(goal);

        if (!force && path.Count > 0 && pathIndex < path.Count && path[path.Count - 1] == goal)
            return;

        List<Vector2Int> newPath = FindPath(start, goal);
        path.Clear();
        if (newPath != null)
        {
            path.AddRange(newPath);
            pathIndex = path.Count > 1 ? 1 : 0; // skip current cell
        }
        else
        {
            pathIndex = 0;
        }
    }

    private void FollowPath()
    {
        if (path.Count == 0)
        {
            MoveToward(player.position);
            return;
        }

        if (pathIndex >= path.Count) pathIndex = path.Count - 1;

        Vector3 target = builder.CellToWorld(path[pathIndex]);
        MoveToward(target);

        if (Vector2.Distance(transform.position, target) <= 0.1f)
        {
            pathIndex++;
            if (pathIndex >= path.Count)
            {
                pathIndex = path.Count - 1;
                repathTimer = 0f;
            }
        }
    }

    private void MoveToward(Vector3 target)
    {
        Vector3 next = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
        transform.position = next;

        Vector3 delta = target - transform.position;
        if (Mathf.Abs(delta.x) > 0.01f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * (delta.x < 0f ? -1f : 1f);
            transform.localScale = scale;
        }
    }

    private List<Vector2Int> FindPath(Vector2Int start, Vector2Int goal)
    {
        if (start == goal) return new List<Vector2Int> { start };
        if (!carved.Contains(start) || !carved.Contains(goal)) return null;

        Queue<Vector2Int> queue = new Queue<Vector2Int>();
        Dictionary<Vector2Int, Vector2Int> cameFrom = new Dictionary<Vector2Int, Vector2Int>();
        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();

        queue.Enqueue(start);
        visited.Add(start);

        Vector2Int[] dirs = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
        bool found = false;

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();
            if (current == goal)
            {
                found = true;
                break;
            }

            for (int i = 0; i < dirs.Length; i++)
            {
                Vector2Int next = current + dirs[i];
                if (visited.Contains(next)) continue;
                if (!carved.Contains(next)) continue;
                visited.Add(next);
                cameFrom[next] = current;
                queue.Enqueue(next);
            }
        }

        if (!found) return null;

        List<Vector2Int> result = new List<Vector2Int>();
        Vector2Int step = goal;
        result.Add(step);
        while (step != start)
        {
            if (!cameFrom.TryGetValue(step, out step))
                return null;
            result.Add(step);
        }
        result.Reverse();
        return result;
    }

    private Vector2Int FindNearestCarved(Vector2Int from)
    {
        if (carved == null || carved.Count == 0) return from;
        if (carved.Contains(from)) return from;

        for (int radius = 1; radius < 50; radius++)
        {
            for (int x = -radius; x <= radius; x++)
            {
                int y = radius - Mathf.Abs(x);
                Vector2Int a = new Vector2Int(from.x + x, from.y + y);
                Vector2Int b = new Vector2Int(from.x + x, from.y - y);
                if (carved.Contains(a)) return a;
                if (carved.Contains(b)) return b;
            }
        }

        foreach (Vector2Int c in carved) return c;
        return from;
    }
}
