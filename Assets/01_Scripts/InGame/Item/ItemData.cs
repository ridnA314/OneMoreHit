using System;

// 아이템 한 종류의 정보. 서버 응답도 그대로 담을 수 있도록 에셋 참조를 넣지 않는다
[Serializable]
public struct ItemData
{
    public string Id;
    public string Name;

    // 도감에 보이는 두 줄 설명
    public string Description;
    public BundleGrade Grade;
    public int Price;
}
