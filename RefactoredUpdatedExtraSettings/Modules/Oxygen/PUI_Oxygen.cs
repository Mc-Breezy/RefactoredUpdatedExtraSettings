using BepInEx.Unity.IL2CPP.Utils.Collections;
using System.Collections;
using UnityEngine;

namespace Recovery
{
    public class PUI_Oxygen : RectTransformComp
    {
        private Transform? _fillPivot;
        private SpriteRenderer? _fillSpriteRenderer;
        private const float DefaultScale = 1f;

        public void SetupComponent()
        {
            _fillPivot = transform.GetChild(1);
            _fillSpriteRenderer = _fillPivot.GetComponentInChildren<SpriteRenderer>();

            Reset();
            SetVisible(false);
        }

        public void Reset()
        {
            _fillPivot.localScale = new Vector3(1, DefaultScale, 1);
            _fillSpriteRenderer.color = Color.white;
        }

        public void SetOxygen(float relative)
        {
            _fillPivot.localScale = new Vector3(1, relative, 1);
            _fillSpriteRenderer.color = Color.Lerp(Color.red, Color.white, relative);
        }

        public void FillOxygenMeter(float relative) =>
            CoroutineManager.StartCoroutine(FillGauge(relative).WrapToIl2Cpp());

        private IEnumerator FillGauge(float relative)
        {
            float fill = 0.0f;
            while (fill < relative)
            {
                fill += 0.1f * Time.deltaTime;
                SetOxygen(fill);
                yield return null;
            }

            SetOxygen(relative);
        }
    }
}
