using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

public enum MapType
{
    None,
}

public class Map : MonoBehaviour
{
    [SerializeField] private Transform m_MapBlocksContainer;
    [SerializeField] private MapBlock m_MapBlockPrefab;
    [SerializeField] private ItemBlock m_ItemBlockPrefab;

    private MapBlock[,] m_MapBlocksGrid;
    public MapBlock[,] Grid => m_MapBlocksGrid;

    [SerializeField, ReadOnly] private MapBlock m_SelectedMapBlock;
    public MapBlock SelectedMapBlock => m_SelectedMapBlock;

    private Vector2 lastSwapA, lastSwapB;

    public void Initialize(MapData data)
    {
        int width = data.width;
        int height = data.height;
        m_MapBlocksGrid = new MapBlock[height, width]; // rows x columns

        for (int x = 0; x < height; x++) // x = rows
        {
            for (int y = 0; y < width; y++) // y = columns
            {
                MapBlock mapBlock = Instantiate(m_MapBlockPrefab, m_MapBlocksContainer);
                mapBlock.position = new Vector2Int(x, y);

                ItemBlock itemObj = Instantiate(m_ItemBlockPrefab, mapBlock.transform);
                ItemBlockType randomType = (ItemBlockType)Random.Range(1, System.Enum.GetValues(typeof(ItemBlockType)).Length);
                itemObj.name = randomType.ToString();
                itemObj.Initialize(randomType);

                mapBlock.SetLinkedItemBlock(itemObj);
                mapBlock.SetMapParent(this);
                m_MapBlocksGrid[x, y] = mapBlock;
            }
        }
    }

    public void Swap(Vector2 a, Vector2 b)
    {
        var itemA = m_MapBlocksGrid[(int)a.x, (int)a.y].LinkedItemBlock;
        var itemB = m_MapBlocksGrid[(int)b.x, (int)b.y].LinkedItemBlock;

        m_MapBlocksGrid[(int)a.x, (int)a.y].SetLinkedItemBlock(itemB);
        m_MapBlocksGrid[(int)b.x, (int)b.y].SetLinkedItemBlock(itemA);

        lastSwapA = a;
        lastSwapB = b;
    }

    public void RevertLastSwap()
    {
        Swap(lastSwapA, lastSwapB);
        Debug.LogWarning("Reverted last swap between " + lastSwapA + " and " + lastSwapB);
    }

    public void ApplyGravity()
    {
        int height = m_MapBlocksGrid.GetLength(0); // rows
        int width = m_MapBlocksGrid.GetLength(1);  // columns

        for (int y = 0; y < width; y++) // column
        {
            for (int x = height - 2; x >= 0; x--) // start from second-to-bottom
            {
                if (m_MapBlocksGrid[x, y].LinkedItemBlock != null) continue;

                for (int k = x - 1; k >= 0; k--) // check above
                {
                    if (m_MapBlocksGrid[k, y].LinkedItemBlock != null)
                    {
                        m_MapBlocksGrid[x, y].SetLinkedItemBlock(m_MapBlocksGrid[k, y].LinkedItemBlock);
                        m_MapBlocksGrid[k, y].SetLinkedItemBlock(null);
                        break;
                    }
                }
            }
        }
    }

    public bool FillEmptySlots()
    {
        bool filled = false;
        int height = m_MapBlocksGrid.GetLength(0);
        int width = m_MapBlocksGrid.GetLength(1);

        for (int x = 0; x < height; x++)
        {
            for (int y = 0; y < width; y++)
            {
                if (m_MapBlocksGrid[x, y].LinkedItemBlock == null)
                {
                    ItemBlock itemObj = Instantiate(m_ItemBlockPrefab, m_MapBlocksGrid[x, y].transform);
                    ItemBlockType type = (ItemBlockType)Random.Range(1, System.Enum.GetValues(typeof(ItemBlockType)).Length);
                    itemObj.name = type.ToString();
                    itemObj.Initialize(type);

                    m_MapBlocksGrid[x, y].SetLinkedItemBlock(itemObj);
                    filled = true;
                }
            }
        }

        return filled;
    }

    public void DestroyMatch(HashSet<Vector2Int> positions, Character currentCharacter)
    {
        foreach (var pos in positions)
        {
            int x = pos.x;
            int y = pos.y;

            MapBlock block = m_MapBlocksGrid[x, y];
            ItemBlock item = block.LinkedItemBlock;

            if (item != null)
            {
                item.OnItemBlockMatched(currentCharacter);
                item.PlayMatchAnimation();
                Destroy(item.gameObject);
                block.SetLinkedItemBlock(null);
            }
        }
    }

    public void SetTargetingMapBlock(MapBlock mapBlock)
    {
        if (m_SelectedMapBlock == null)
        {
            m_SelectedMapBlock = mapBlock;
        }
    }

    public void ClearTargetingMapBlock()
    {
        m_SelectedMapBlock = null;
    }

    public bool IsValidPosition(Vector2Int pos)
    {
        int height = m_MapBlocksGrid.GetLength(0);
        int width = m_MapBlocksGrid.GetLength(1);

        return pos.x >= 0 && pos.y >= 0 && pos.x < height && pos.y < width;
    }

    public void HandleSwipe(SwipeDirection direction)
    {
        if (m_SelectedMapBlock == null || InputHandler.instance.HasSwapped)
            return;

        Vector2Int dir = GetDirectionOffset(direction);
        Vector2Int targetPos = m_SelectedMapBlock.position + dir;

        if (IsValidPosition(targetPos))
        {
            Swap(m_SelectedMapBlock.position, targetPos);
            InputHandler.instance.DisableInput();
        }

        m_SelectedMapBlock = null;
    }

    private Vector2Int GetDirectionOffset(SwipeDirection dir)
    {
        return dir switch
        {
            SwipeDirection.Up => new Vector2Int(-1, 0),    // move to row above
            SwipeDirection.Down => new Vector2Int(1, 0),   // move to row below
            SwipeDirection.Left => new Vector2Int(0, -1),  // move to column left
            SwipeDirection.Right => new Vector2Int(0, 1),  // move to column right
            _ => Vector2Int.zero
        };
    }
}
