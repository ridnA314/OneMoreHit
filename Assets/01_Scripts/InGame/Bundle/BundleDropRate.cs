using System;

// 등급 하나의 등장 가중치. 서버 응답도 그대로 담을 수 있도록 에셋 참조를 넣지 않는다
[Serializable]
public struct BundleDropRate
{
    public BundleGrade Grade;
    public int Weight;
}
