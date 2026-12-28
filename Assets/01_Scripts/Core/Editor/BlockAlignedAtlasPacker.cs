using System;
using UnityEditor.U2D;
using UnityEngine;

// 프레임을 시트에서와 같은 4×4픽셀 칸에 맞춰 아틀라스에 담는다.
// 텍스처 압축(DXT)은 칸 단위로 저장하므로, 칸이 맞아야 비슷한 프레임끼리 같은 데이터가 되어 빌드 파일이 작아진다
[CreateAssetMenu(fileName = "BlockAlignedAtlasPacker", menuName = "OneMoreHit/Block Aligned Atlas Packer")]
public class BlockAlignedAtlasPacker : ScriptablePacker
{
    private const int BlockSize = 4;

    // 키가 큰 프레임부터 왼쪽에서 오른쪽으로 한 줄씩 채운다
    public override bool Pack(SpriteAtlasPackingSettings config, SpriteAtlasTextureSettings setting, PackerData input)
    {
        int pageSize = setting.maxTextureSize;
        int x = 0;
        int y = 0;
        int page = 0;
        int rowHeight = 0;

        foreach (int index in SortByHeight(input))
        {
            SpriteData sprite = input.spriteData[index];
            RectInt rect = sprite.rect;

            // 칸의 왼쪽 아래에서 얼마나 떨어져 있었는지를 아틀라스에서도 지킨다
            int offsetX = rect.x % BlockSize;
            int offsetY = rect.y % BlockSize;
            int width = RoundUpToBlock(offsetX + rect.width + config.padding);
            int height = RoundUpToBlock(offsetY + rect.height + config.padding);

            if (width > pageSize || height > pageSize)
            {
                Debug.LogError($"아틀라스 한 장({pageSize}px)보다 큰 프레임이 있습니다: {rect.width}×{rect.height}");
                return false;
            }

            if (x + width > pageSize)
            {
                x = 0;
                y += rowHeight;
                rowHeight = 0;
            }

            if (y + height > pageSize)
            {
                x = 0;
                y = 0;
                rowHeight = 0;
                page++;
            }

            sprite.output = new SpritePack { x = x + offsetX, y = y + offsetY, page = page };
            input.spriteData[index] = sprite;

            x += width;
            rowHeight = Mathf.Max(rowHeight, height);
        }

        return true;
    }

    // 높이가 같으면 받은 순서를 지켜, 정렬할 때마다 자리가 바뀌지 않게 한다
    private static int[] SortByHeight(PackerData input)
    {
        var order = new int[input.spriteData.Length];
        var heights = new int[order.Length];

        for (int i = 0; i < order.Length; i++)
        {
            order[i] = i;
            heights[i] = input.spriteData[i].rect.height;
        }

        Array.Sort(order, (a, b) => heights[a] != heights[b] ? heights[b].CompareTo(heights[a]) : a.CompareTo(b));
        return order;
    }

    private static int RoundUpToBlock(int value)
    {
        return (value + BlockSize - 1) / BlockSize * BlockSize;
    }
}
