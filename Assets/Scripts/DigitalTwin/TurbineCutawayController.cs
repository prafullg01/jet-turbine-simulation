using UnityEngine;

namespace DigitalTwin
{
    /// <summary>
    /// Controls smooth animated Exploded / Cutaway inspection view for all 4 turbine archetypes.
    /// Smoothly lifts/slides outer casings, cowls, and covers to expose internal spinning rotors,
    /// Francis runner, shafts, and gearboxes for visual inspection.
    /// </summary>
    public class TurbineCutawayController : MonoBehaviour
    {
        public bool isCutawayActive = false;
        private float cutawayProgress = 0f;
        public float animationSpeed = 2.5f;

        // Cached movable casing parts per turbine
        private Transform steamUpperCasing;
        private Vector3 steamCasingOrigPos;

        private Transform hydroUpperDome;
        private Vector3 hydroDomeOrigPos;

        private Transform windNacelleCanopy;
        private Vector3 windCanopyOrigPos;

        private Transform gasBypassCowlL;
        private Transform gasBypassCowlR;
        private Vector3 gasCowlLOrigPos;
        private Vector3 gasCowlROrigPos;

        private void Start()
        {
            FindCutawayParts();
        }

        public void FindCutawayParts()
        {
            // Steam Turbine Upper Casing
            GameObject steamUpper = GameObject.Find("Upper_Casing_Shell");
            if (steamUpper != null)
            {
                steamUpperCasing = steamUpper.transform;
                steamCasingOrigPos = steamUpperCasing.localPosition;
            }

            // Hydro Generator Dome & Upper Scroll
            GameObject hydroDome = GameObject.Find("Synchronous_Generator_Dome");
            if (hydroDome != null)
            {
                hydroUpperDome = hydroDome.transform;
                hydroDomeOrigPos = hydroUpperDome.localPosition;
            }

            // Wind Nacelle Canopy
            GameObject windCanopy = GameObject.Find("Nacelle_Canopy");
            if (windCanopy != null)
            {
                windNacelleCanopy = windCanopy.transform;
                windCanopyOrigPos = windNacelleCanopy.localPosition;
            }

            // Gas Turbine Cowl Halves (if present)
            GameObject cowl1 = GameObject.Find("Cowl_Left");
            GameObject cowl2 = GameObject.Find("Cowl_Right");
            if (cowl1 != null) { gasBypassCowlL = cowl1.transform; gasCowlLOrigPos = gasBypassCowlL.localPosition; }
            if (cowl2 != null) { gasBypassCowlR = cowl2.transform; gasCowlROrigPos = gasBypassCowlR.localPosition; }
        }

        public void ToggleCutaway()
        {
            isCutawayActive = !isCutawayActive;
            FindCutawayParts();
        }

        private void Update()
        {
            float target = isCutawayActive ? 1.0f : 0.0f;
            cutawayProgress = Mathf.MoveTowards(cutawayProgress, target, Time.deltaTime * animationSpeed);

            // Animate Steam Casing lifting up along Y by 0.9m
            if (steamUpperCasing != null)
            {
                steamUpperCasing.localPosition = Vector3.Lerp(steamCasingOrigPos, steamCasingOrigPos + new Vector3(0, 0.95f, 0), cutawayProgress);
            }

            // Animate Hydro Generator Dome lifting up along Y by 0.8m
            if (hydroUpperDome != null)
            {
                hydroUpperDome.localPosition = Vector3.Lerp(hydroDomeOrigPos, hydroDomeOrigPos + new Vector3(0, 0.85f, 0), cutawayProgress);
            }

            // Animate Wind Nacelle Canopy sliding back along Z by -0.7m
            if (windNacelleCanopy != null)
            {
                windNacelleCanopy.localPosition = Vector3.Lerp(windCanopyOrigPos, windCanopyOrigPos + new Vector3(0, 0.35f, -0.75f), cutawayProgress);
            }

            // Animate Gas Cowls splitting sideways along X
            if (gasBypassCowlL != null)
            {
                gasBypassCowlL.localPosition = Vector3.Lerp(gasCowlLOrigPos, gasCowlLOrigPos + new Vector3(-0.6f, 0, 0), cutawayProgress);
            }
            if (gasBypassCowlR != null)
            {
                gasBypassCowlR.localPosition = Vector3.Lerp(gasCowlROrigPos, gasCowlROrigPos + new Vector3(0.6f, 0, 0), cutawayProgress);
            }
        }
    }
}
