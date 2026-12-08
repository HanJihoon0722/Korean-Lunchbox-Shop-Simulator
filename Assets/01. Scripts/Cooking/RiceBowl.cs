// 일회용 보울. 주걱으로 밥을 담고, 밥이 있으면 썬 치킨과 계란지단을 순서 없이 하나씩 얹는다
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class RiceBowl : MonoBehaviour, IItemReceiver
    {
        [Tooltip("밥을 담으면 켜지는 밥 모양. 원점이 보울 바닥이다.")]
        [SerializeField] private GameObject rice;
        [SerializeField] private ItemData chickenKind;
        [SerializeField] private ItemData jidanKind;
        [Header("썬 치킨. 물건 대신 낱개 조각을 장작불처럼 가운데로 기대 세운다")]
        [Tooltip("조각 더미 가운데(보울 로컬 m). y는 쓰지 않는다.")]
        [SerializeField] private Vector3 chickenPosition;
        [Tooltip("가운데 조각 메시와 양 끝 조각 메시. 7조각 중 2개가 끝 조각이다.")]
        [SerializeField] private Mesh[] chickenPieceMeshes;
        [SerializeField] private Mesh[] chickenEndMeshes;
        [SerializeField] private int chickenPieces = 7;
        [Tooltip("조각 가운데가 놓이는 고리 반지름(m)의 최소, 최대.")]
        [SerializeField] private Vector2 chickenRadius = new Vector2(0.02f, 0.03f);
        [Tooltip("조각이 서는 기울기(도)의 최소, 최대. 0이면 누워 있고, 클수록 안쪽 끝이 가운데로 높이 올라간다.")]
        [SerializeField] private Vector2 chickenTilt = new Vector2(20f, 34f);
        [Tooltip("조각 바깥 끝이 닿는 높이(보울 로컬 m). 밥 면 높이에 맞춘다.")]
        [SerializeField] private float chickenBaseY = 0.036f;
        [Header("계란지단. 물건은 밥 위에 깔고, 작은 덩이 몇 개를 치킨 사이와 위에 얹는다")]
        [SerializeField] private Vector3 jidanPosition = new Vector3(0f, 0.032f, 0f);
        [SerializeField] private Vector3 jidanEuler;
        [SerializeField] private float jidanScale = 0.8f;
        [SerializeField] private Mesh[] jidanTopMeshes;
        [SerializeField] private int jidanTopCount = 4;
        [SerializeField] private float jidanTopScale = 0.55f;
        [Tooltip("위 지단 덩이가 놓이는 고리 반지름(m)의 최소, 최대.")]
        [SerializeField] private Vector2 jidanTopRadius = new Vector2(0.008f, 0.03f);
        [Tooltip("위 지단 덩이 높이(보울 로컬 m). 치킨이 있을 때와 없을 때다.")]
        [SerializeField] private float jidanTopOnChicken = 0.06f;
        [SerializeField] private float jidanTopOnRice = 0.04f;

        private TrayNest nest;
        private Item chicken;
        private Item jidan;
        // 담긴 밥(쌀 기준 g). 밥 무게는 두 배다.
        private int riceGrams;
        // 보울마다 조각 모양이 다르도록 정한 씨앗. 다시 놓아도 같은 모양이다.
        private int seed;
        private readonly List<MeshRenderer> chickenShown = new List<MeshRenderer>();
        private readonly List<GameObject> jidanShown = new List<GameObject>();

        public bool IsEmpty => riceGrams <= 0 && chicken == null && jidan == null;
        // 다른 보울이 위에 겹친 보울에는 담지 않는다.
        public bool CanAddRice => riceGrams <= 0 && (nest == null || !nest.HasUpper);

        private void Awake()
        {
            nest = GetComponent<TrayNest>();
            seed = Random.Range(0, int.MaxValue - 1);
            rice.SetActive(false);
        }

        public void AddRice(int grams)
        {
            riceGrams = grams;
            rice.SetActive(true);
        }

        public bool CanReceive(Item item) =>
            riceGrams > 0 && item.IsPiece
            && ((item.Data == chickenKind && chicken == null) || (item.Data == jidanKind && jidan == null));

        public void Receive(Item item)
        {
            if (item.Data == chickenKind)
            {
                chicken = item;
                item.PutInto(transform, chickenPosition);
                item.HideAll();
                ShowChicken();
            }
            else
            {
                jidan = item;
                item.PutInto(transform, jidanPosition);
                item.transform.localRotation = Quaternion.Euler(jidanEuler);
                item.transform.localScale = Vector3.one * jidanScale;
            }
            // 위 지단 덩이는 치킨이 있으면 치킨 위로 올라가므로 무엇을 얹든 다시 놓는다.
            ShowJidanTop();
        }

        public void Describe(InfoSheet sheet)
        {
            if (IsEmpty) return;
            sheet.AddRow(null, Loc.Get("bowl.rice"), $"{riceGrams * 2:N0}g");
            if (jidan != null) sheet.AddRow(jidan.Data.Icon, jidan.Data.DisplayName);
            if (chicken != null) sheet.AddRow(chicken.Data.Icon, chicken.Data.DisplayName);
        }

        // 조각마다 가운데를 둘러싼 고리에 놓고, 바깥 끝은 밥에 닿고 안쪽 끝은 가운데로 올라가게 기울여 서로 기대게 한다.
        private void ShowChicken()
        {
            var rng = new System.Random(seed);
            var start = Next(rng, 0f, 360f);
            var mats = chicken.GetComponentInChildren<MeshRenderer>(true).sharedMaterials;
            for (var i = 0; i < chickenPieces; i++)
            {
                var isEnd = (i == 0 || i == chickenPieces - 1) && chickenEndMeshes.Length > 0;
                var meshes = isEnd ? chickenEndMeshes : chickenPieceMeshes;
                var mesh = meshes[rng.Next(meshes.Length)];
                var yaw = start + i * 360f / chickenPieces + Next(rng, -15f, 15f);
                var tilt = Next(rng, chickenTilt.x, chickenTilt.y) * Mathf.Deg2Rad;
                var outward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                var side = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
                // 조각의 긴 축(로컬 X)이 가운데 위쪽을 향하고, 단면(로컬 Y)은 바깥 위를 본다.
                var axis = -outward * Mathf.Cos(tilt) + Vector3.up * Mathf.Sin(tilt);
                // 끝 조각은 단면이 아래(-Y)에만 있으므로 뒤집어 단면이 바깥 위를 보게 한다.
                var normal = Vector3.Cross(side, axis) * (isEnd ? -1f : 1f);
                var rotation = Quaternion.AngleAxis(Next(rng, -25f, 25f), axis) * Quaternion.LookRotation(Vector3.Cross(axis, normal), normal);
                var half = mesh.bounds.extents.x;
                var center = new Vector3(chickenPosition.x, chickenBaseY + half * Mathf.Sin(tilt), chickenPosition.z)
                    + outward * Next(rng, chickenRadius.x, chickenRadius.y);
                var go = new GameObject("치킨 조각");
                go.transform.SetParent(transform, false);
                go.transform.SetLocalPositionAndRotation(center, rotation);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterials = mats;
                chickenShown.Add(r);
            }
        }

        // 지단 작은 덩이를 치킨 조각 사이사이에 얹는다. 치킨이 없으면 밥 위에 얹는다.
        private void ShowJidanTop()
        {
            foreach (var go in jidanShown) Destroy(go);
            jidanShown.Clear();
            if (jidan == null || jidanTopMeshes.Length == 0) return;
            var rng = new System.Random(seed + 1);
            var start = Next(rng, 0f, 360f);
            var mats = jidan.GetComponentInChildren<MeshRenderer>(true).sharedMaterials;
            var y = chicken != null ? jidanTopOnChicken : jidanTopOnRice;
            for (var i = 0; i < jidanTopCount; i++)
            {
                var yaw = start + i * 360f / jidanTopCount + Next(rng, -20f, 20f);
                var offset = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * Next(rng, jidanTopRadius.x, jidanTopRadius.y);
                var go = new GameObject("지단 덩이");
                go.transform.SetParent(transform, false);
                go.transform.SetLocalPositionAndRotation(new Vector3(offset.x, y + Next(rng, -0.004f, 0.004f), offset.z),
                    Quaternion.Euler(Next(rng, -15f, 15f), Next(rng, 0f, 360f), Next(rng, -15f, 15f)));
                go.transform.localScale = Vector3.one * jidanTopScale;
                go.AddComponent<MeshFilter>().sharedMesh = jidanTopMeshes[rng.Next(jidanTopMeshes.Length)];
                go.AddComponent<MeshRenderer>().sharedMaterials = mats;
                jidanShown.Add(go);
            }
        }

        // 보울에 든 채 식어 얼어붙으면 치킨 조각도 서리빛으로 바꾼다.
        private void LateUpdate()
        {
            if (chicken == null || chickenShown.Count == 0) return;
            var mats = chicken.GetComponentInChildren<MeshRenderer>(true).sharedMaterials;
            if (mats.Length == 0 || chickenShown[0].sharedMaterial == mats[0]) return;
            foreach (var r in chickenShown) r.sharedMaterials = mats;
        }

        private static float Next(System.Random rng, float min, float max) => Mathf.Lerp(min, max, (float)rng.NextDouble());
    }
}
