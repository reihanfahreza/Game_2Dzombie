using UnityEngine;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Single Responsibility — Animasi Cut-In 60 FPS Popup Welcome &amp; Base Tour]
    /// Menggerakkan garis komik diagonal, sunburst berputar, partikel bara api, efek masuk Hero,
    /// dan kilau CTA pada layar 23_TutorialOverlay.
    /// </summary>
    public partial class OutbreakTutorialOverlay
    {
        private void EnsureAnimState()
        {
            if (!_capturedAnimBases)
            {
                if (cutInGroup != null) _cutInBasePos = cutInGroup.anchoredPosition;
                if (topPillRect != null) _topPillBasePos = topPillRect.anchoredPosition;
                if (welcomeHeroRect != null) _heroBasePos = welcomeHeroRect.anchoredPosition;
                if (welcomeHeroShadowRect != null) _heroShadowBasePos = welcomeHeroShadowRect.anchoredPosition;
                if (tourHeroRect != null) _tourHeroBasePos = tourHeroRect.anchoredPosition;
                _capturedAnimBases = true;
            }

            if (welcomeStreaks != null && (_streakProg == null || _streakProg.Length != welcomeStreaks.Length))
            {
                int n = welcomeStreaks.Length;
                _streakProg = new float[n];
                _streakY = new float[n];
                _streakSpeed = new float[n];
                for (int i = 0; i < n; i++)
                {
                    _streakProg[i] = (float)i / Mathf.Max(1, n);
                    _streakY[i] = Mathf.Lerp(-268f, -44f, (i + 0.5f) / Mathf.Max(1, n));
                    _streakSpeed[i] = Mathf.Lerp(0.42f, 0.78f, (i % 3) * 0.5f);
                }
            }

            if (welcomeEmbers != null && (_emberX == null || _emberX.Length != welcomeEmbers.Length))
            {
                int n = welcomeEmbers.Length;
                _emberX = new float[n];
                _emberY = new float[n];
                _emberSpeed = new float[n];
                _emberPhase = new float[n];
                for (int i = 0; i < n; i++)
                {
                    float f = (i + 0.5f) / Mathf.Max(1, n);
                    _emberX[i] = Mathf.Lerp(32f, 470f, (f * 1.618f) % 1f);
                    _emberY[i] = Mathf.Lerp(-304f, -14f, f);
                    _emberSpeed[i] = Mathf.Lerp(46f, 108f, ((i * 37) % 10) / 10f);
                    _emberPhase[i] = i * 1.17f;
                }
            }
        }

        private void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            float t = Time.unscaledTime;

            if (_mode == TutorialMode.Welcome && welcomePanel != null && welcomePanel.activeSelf)
            {
                EnsureAnimState();
                UpdateWelcomeCutInAnimation(dt, t);
            }
            else if (_mode == TutorialMode.LobbyTour)
            {
                EnsureAnimState();
                UpdateLobbyTourAnimation(dt, t);
            }
        }

        private void UpdateLobbyTourAnimation(float dt, float t)
        {
            if (arrow != null)
            {
                float bob = Mathf.Sin(t * 5.2f) * 8f;
                Vector2 dir = _arrowBaseRot == 0f ? new Vector2(0f, -1f)
                    : (_arrowBaseRot == 180f ? new Vector2(0f, 1f)
                    : (_arrowBaseRot < 0f ? new Vector2(-1f, 0f) : new Vector2(1f, 0f)));
                arrow.anchoredPosition = _arrowBasePos + dir * bob;
            }
            if (tourStripesRaw != null)
            {
                Rect uv = tourStripesRaw.uvRect;
                uv.x = (uv.x - dt * 0.48f) % 1f;
                tourStripesRaw.uvRect = uv;
            }
            if (tourBurstRays != null)
                tourBurstRays.localEulerAngles = new Vector3(0f, 0f, (t * 16f) % 360f);
            if (tourHeroRect != null)
                tourHeroRect.anchoredPosition = _tourHeroBasePos + new Vector2(0f, Mathf.Sin(t * 2.8f) * 3.5f);
        }

        private void UpdateWelcomeCutInAnimation(float dt, float t)
        {
            float elapsed = Mathf.Max(0f, t - _welcomeOpenTime);
            float stripT = Mathf.Clamp01(elapsed / 0.28f);
            float stripEase = 1f - Mathf.Pow(1f - stripT, 3f);
            if (cutInGroup != null)
                cutInGroup.anchoredPosition = _cutInBasePos + new Vector2(0f, Mathf.Lerp(-165f, 0f, stripEase));

            float pillT = Mathf.Clamp01(elapsed / 0.26f);
            float pillEase = 1f - Mathf.Pow(1f - pillT, 3f);
            if (topPillRect != null)
                topPillRect.anchoredPosition = _topPillBasePos + new Vector2(0f, Mathf.Lerp(36f, 0f, pillEase));

            if (topPillDot != null)
            {
                float pulse = 0.45f + 0.55f * (0.5f + 0.5f * Mathf.Sin(t * 5.6f));
                topPillDot.color = new Color(0.92f, 0.14f, 0.18f, pulse);
            }

            if (welcomeStripesRaw != null)
            {
                Rect uv = welcomeStripesRaw.uvRect;
                uv.x = (uv.x - dt * 0.52f) % 1f;
                welcomeStripesRaw.uvRect = uv;
            }

            if (welcomeBurstRays != null)
                welcomeBurstRays.localEulerAngles = new Vector3(0f, 0f, (t * 18f) % 360f);
            if (welcomeBurstImg != null)
            {
                float a = 0.30f + 0.14f * (0.5f + 0.5f * Mathf.Sin(t * 3.2f));
                welcomeBurstImg.color = new Color(1f, 0.92f, 0.85f, a);
            }

            if (welcomeStreaks != null && _streakProg != null)
            {
                for (int i = 0; i < welcomeStreaks.Length; i++)
                {
                    if (welcomeStreaks[i] == null) continue;
                    _streakProg[i] = (_streakProg[i] + dt * _streakSpeed[i]) % 1f;
                    float p = _streakProg[i];
                    float x = Mathf.Lerp(-140f, 650f, p);
                    float y = _streakY[i] + (p - 0.5f) * 90f;
                    welcomeStreaks[i].anchoredPosition = new Vector2(x, y);
                    if (welcomeStreakImgs != null && i < welcomeStreakImgs.Length && welcomeStreakImgs[i] != null)
                    {
                        float fade = Mathf.Sin(p * Mathf.PI);
                        Color c = (i % 2 == 0) ? new Color(1f, 0.82f, 0.14f, fade * 0.46f) : new Color(1f, 0.95f, 0.92f, fade * 0.32f);
                        welcomeStreakImgs[i].color = c;
                    }
                }
            }

            if (welcomeEmbers != null && _emberY != null)
            {
                for (int i = 0; i < welcomeEmbers.Length; i++)
                {
                    if (welcomeEmbers[i] == null) continue;
                    _emberY[i] += dt * _emberSpeed[i];
                    _emberX[i] += dt * (_emberSpeed[i] * 0.32f);
                    if (_emberY[i] > -8f || _emberX[i] > 550f)
                    {
                        _emberY[i] = -312f;
                        _emberX[i] = ((i * 97f + t * 53f) % 440f) + 18f;
                    }
                    float sway = Mathf.Sin(t * 3.1f + _emberPhase[i]) * 10f;
                    welcomeEmbers[i].anchoredPosition = new Vector2(_emberX[i] + sway, _emberY[i]);
                    float normH = Mathf.InverseLerp(-312f, -8f, _emberY[i]);
                    float alpha = Mathf.Sin(Mathf.Clamp01(normH) * Mathf.PI) * 0.88f;
                    if (welcomeEmberImgs != null && i < welcomeEmberImgs.Length && welcomeEmberImgs[i] != null)
                    {
                        Color ec = (i % 3 == 0) ? new Color(1f, 0.85f, 0.16f, alpha) : new Color(1f, 0.48f, 0.18f, alpha);
                        welcomeEmberImgs[i].color = ec;
                    }
                }
            }

            float heroT = Mathf.Clamp01(elapsed / 0.36f);
            float overshoot = 1f + 1.35f * Mathf.Pow(heroT - 1f, 3f) + 0.35f * Mathf.Pow(heroT - 1f, 2f);
            float punchX = Mathf.Lerp(-160f, 0f, heroT >= 1f ? 1f : overshoot);
            float bobY = Mathf.Sin(t * 2.5f) * 4.5f;
            float tiltZ = Mathf.Sin(t * 1.9f) * 1.0f;
            if (welcomeHeroRect != null)
            {
                welcomeHeroRect.anchoredPosition = _heroBasePos + new Vector2(punchX, bobY);
                welcomeHeroRect.localEulerAngles = new Vector3(0f, 0f, tiltZ);
            }
            if (welcomeHeroShadowRect != null)
            {
                welcomeHeroShadowRect.anchoredPosition = _heroShadowBasePos + new Vector2(punchX, bobY);
                welcomeHeroShadowRect.localEulerAngles = new Vector3(0f, 0f, tiltZ);
            }
            if (welcomeNameplateRect != null)
            {
                float npT = Mathf.Clamp01((elapsed - 0.10f) / 0.24f);
                float npScale = Mathf.Lerp(0.75f, 1f, 1f - Mathf.Pow(1f - npT, 3f));
                welcomeNameplateRect.localScale = new Vector3(npScale, npScale, 1f);
            }

            if (welcomeCtaSheen != null)
            {
                _sheenTimer += dt;
                const float period = 2.8f;
                const float sweepDur = 0.55f;
                float cyc = _sheenTimer % period;
                if (cyc < sweepDur)
                {
                    float sp = cyc / sweepDur;
                    welcomeCtaSheen.gameObject.SetActive(true);
                    welcomeCtaSheen.anchoredPosition = new Vector2(Mathf.Lerp(-60f, 390f, sp), -35f);
                }
                else
                {
                    welcomeCtaSheen.gameObject.SetActive(false);
                }
            }
        }
    }
}
