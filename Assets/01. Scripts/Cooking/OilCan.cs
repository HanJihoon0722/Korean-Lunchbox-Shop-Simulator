// 18L 식용유 통. 가득 찬 통을 튀김기에 부으면 같은 자리에 빈 통이 남고, 빈 통에 튀김기 기름을 빼 담으면 버릴 폐식용유 통이 된다
using Dosirak.Data;
using Dosirak.Interaction;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class OilCan : MonoBehaviour
    {
        [SerializeField] private ItemData emptyKind;
        [Tooltip("튀김기에서 뺀 기름이 담긴 통. 이름은 새 통과 같고, 쓰레기라 쓰레기통에 버린다.")]
        [SerializeField] private ItemData usedKind;
        [Tooltip("기름 게이지에서 깨끗한 구간이 끝나는 자리(0~1). 튀김기의 값과 맞춘다.")]
        [SerializeField] private float cleanUntil = 0.8f;
        [Tooltip("부을 때 보이는 기름 줄기. 원점이 통 입구이고 아래로 1m 뻗은 모델이다.")]
        [SerializeField] private Transform stream;

        private Item item;

        public Item Item => item;
        // 새 기름이 가득 든 통. 튀김기에 붓는다.
        public bool IsFull => item.Data != emptyKind && item.Data != usedKind;
        public bool IsEmpty => item.Data == emptyKind;
        // 담긴 기름의 더러움(0~1). 새 통은 0이다.
        public float Dirt { get; private set; }

        // 기름이 든 통은 튀김기와 같은 기름 게이지를 보인다. 빈 통은 이름만 보인다.
        public void DescribeOil(InfoSheet sheet)
        {
            if (!IsEmpty) FryerOil.DescribeGauge(sheet, Dirt, cleanUntil);
        }

        private void Awake()
        {
            item = GetComponent<Item>();
            stream.gameObject.SetActive(false);
        }

        // 통이 기울어 있어도 줄기는 곧장 아래로, 입구에서 surfaceY 높이까지 뻗는다.
        public void ShowStream(float surfaceY)
        {
            var length = stream.position.y - surfaceY;
            stream.gameObject.SetActive(length > 0f);
            if (length <= 0f) return;
            stream.rotation = Quaternion.identity;
            stream.localScale = new Vector3(1f, length / stream.parent.lossyScale.y, 1f);
        }

        public void HideStream() => stream.gameObject.SetActive(false);

        public void Empty()
        {
            HideStream();
            Dirt = 0f;
            item.ChangeData(emptyKind);
        }

        // 튀김기에서 뺀 기름을 담는다.
        public void FillUsed(float dirt)
        {
            Dirt = dirt;
            item.ChangeData(usedKind);
        }
    }
}
