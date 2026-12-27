// 설명 패널 한 장에 보일 내용(이름, 눈송이, 내용물 줄, 메모, 게이지, 체온계)을 담는 그릇
using System.Collections.Generic;
using UnityEngine;

namespace Dosirak.Interaction
{
    public sealed class InfoSheet
    {
        public readonly struct Row
        {
            public readonly Texture2D Icon;
            public readonly string Name;
            // 오른쪽 끝에 붙는 값 ("x6"). 없으면 빈 글자.
            public readonly string Value;

            public Row(Texture2D icon, string name, string value)
            {
                Icon = icon;
                Name = name;
                Value = value;
            }
        }

        private readonly List<Row> rows = new List<Row>();

        public string Title { get; set; } = "";
        // 이름 줄 오른쪽 끝에 작게 붙는 개수 ("40/40개"). 없으면 빈 글자.
        public string Count { get; set; } = "";
        // 냉장 보관이 필요한 것이 있으면 이름 옆에 눈송이를 띄운다.
        public bool Cold { get; set; }
        public IReadOnlyList<Row> Rows => rows;
        // 내용물 아래 한 줄 (익힘 상태 등). 없으면 빈 글자.
        public string Note { get; set; } = "";
        // 참이면 지금은 쓸 수 없는 대상이다. 패널을 흐리게 하고 메모를 빨갛게 쓴다.
        public bool Disabled { get; set; }

        public readonly struct Gauge
        {
            public readonly string Name;
            public readonly float Value;
            // 게이지에 긋는 선 두 개의 자리(0~1). 잘 익기 시작하는 곳과 타기 시작하는 곳.
            public readonly Vector2 Marks;
            public readonly string Text;
            // 게이지 모양. 튀김(세 구간)과 기름(깨끗함, 더러움 두 구간)이 있다.
            public readonly GaugeKind Kind;

            public Gauge(string name, float value, Vector2 marks, string text, GaugeKind kind)
            {
                Name = name;
                Value = value;
                Marks = marks;
                Text = text;
                Kind = kind;
            }
        }

        private readonly List<Gauge> gauges = new List<Gauge>();
        // 위에서부터 차례로 보이는 게이지. 팬은 윗면과 아랫면 둘이다.
        public IReadOnlyList<Gauge> Gauges => gauges;

        public bool HasThermometer { get; private set; }
        public float Temperature { get; private set; }
        public bool Frozen { get; private set; }

        public bool IsEmpty => Title.Length == 0 && rows.Count == 0 && Note.Length == 0 && gauges.Count == 0 && !HasThermometer;

        public void AddRow(Texture2D icon, string name, string value = "") => rows.Add(new Row(icon, name, value));

        public void AddGauge(string name, float value, Vector2 marks, string text, GaugeKind kind = GaugeKind.Cooking) =>
            gauges.Add(new Gauge(name, Mathf.Clamp01(value), marks, text, kind));

        public void SetThermometer(float temperature, bool frozen)
        {
            HasThermometer = true;
            Temperature = Mathf.Clamp01(temperature);
            Frozen = frozen;
        }

        public void Clear()
        {
            rows.Clear();
            Title = "";
            Count = "";
            Cold = false;
            Note = "";
            Disabled = false;
            gauges.Clear();
            HasThermometer = false;
        }
    }

    public enum GaugeKind
    {
        Cooking,
        Oil,
    }
}
