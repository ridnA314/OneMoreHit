// 파밍 효과
public enum UpgradeEffect
{
    // 보따리가 나올 때까지 필요한 눈물 게이지를 값만큼 줄인다
    TearGaugeReduction,

    // 해당 등급 아이템의 판매가를 비율만큼 올린다
    ItemValue,

    // 해당 등급 보따리의 등장 가중치를 비율만큼 올린다
    BundleWeight,

    // 한 번에 나오는 보따리를 값만큼 늘린다
    BundleCount,

    // 보따리 하나에서 나오는 아이템을 값만큼 늘린다
    ItemCount,
}
