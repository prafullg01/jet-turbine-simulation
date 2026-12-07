using UnityEngine;

namespace DigitalTwin
{
    public enum RealTurbineType
    {
        GasTurbine_JetAero,         // Aviation / Aero-derivative Turbofan
        SteamTurbine_PowerPlant,    // Supercritical Baseload Steam Turbine
        HydroTurbine_Francis,       // Hydroelectric Dam Water Turbine
        WindTurbine_HAWT            // Renewable Utility Wind Turbine
    }

    /// <summary>
    /// Procedurally constructs authentic, highly detailed 3D models for real-life turbine archetypes:
    /// - Steam Turbine (Separable upper/lower split casing, thermal lagging, barring motor, steam chest, valve handwheels)
    /// - Hydro Turbine (Spiral volute scroll case, penstock valve, stay vanes, wicket gates, Francis runner, draft tube)
    /// - Wind Turbine (Tubular tower, separable canopy, internal planetary gearbox, disc brake, spinning anemometer, aerofoil blades)
    /// Features concrete plinths with safety hazard markings and cutaway inspection support.
    /// </summary>
    public static class RealTurbineModelGenerator
    {
        public static GameObject BuildSteamTurbine(Transform parent, Vector3 localPosition, Material bodyMat, Material accentMat)
        {
            GameObject root = new GameObject("Steam_Turbine_Assembly");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPosition;

            // 1. Heavy Foundation Plinth with Hazard Safety Borders
            GameObject baseBed = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseBed.name = "Concrete_Bedplate";
            baseBed.transform.SetParent(root.transform, false);
            baseBed.transform.localPosition = new Vector3(0, -0.48f, 0);
            baseBed.transform.localScale = new Vector3(2.0f, 0.28f, 3.8f);
            ApplyMaterial(baseBed, accentMat, new Color(0.24f, 0.26f, 0.3f));

            // Hazard Warning Stripes on base edges
            CreateHazardStripe(baseBed.transform, new Vector3(0, 0.52f, 1.85f), new Vector3(1.95f, 0.04f, 0.12f));
            CreateHazardStripe(baseBed.transform, new Vector3(0, 0.52f, -1.85f), new Vector3(1.95f, 0.04f, 0.12f));

            // 2. Lower Stationary Casing Shell & Parting Flange
            GameObject lowerCasing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            lowerCasing.name = "Lower_Casing_Shell";
            lowerCasing.transform.SetParent(root.transform, false);
            lowerCasing.transform.localPosition = new Vector3(0, -0.1f, 0);
            lowerCasing.transform.localRotation = Quaternion.Euler(90f, 0, 0);
            lowerCasing.transform.localScale = new Vector3(1.22f, 1.15f, 1.22f);
            ApplyMaterial(lowerCasing, bodyMat, new Color(0.42f, 0.45f, 0.5f));

            GameObject flange = GameObject.CreatePrimitive(PrimitiveType.Cube);
            flange.name = "Parting_Flange";
            flange.transform.SetParent(root.transform, false);
            flange.transform.localPosition = new Vector3(0, 0, 0);
            flange.transform.localScale = new Vector3(1.48f, 0.09f, 2.6f);
            ApplyMaterial(flange, accentMat, new Color(0.35f, 0.38f, 0.42f));

            // 3. Separable Upper Casing Shell (Supports Cutaway View Animation)
            GameObject upperCasing = new GameObject("Upper_Casing_Shell");
            upperCasing.transform.SetParent(root.transform, false);
            upperCasing.transform.localPosition = Vector3.zero;

            GameObject upperShellBody = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            upperShellBody.name = "Upper_Shell_Body";
            upperShellBody.transform.SetParent(upperCasing.transform, false);
            upperShellBody.transform.localPosition = new Vector3(0, 0.18f, 0);
            upperShellBody.transform.localRotation = Quaternion.Euler(90f, 0, 0);
            upperShellBody.transform.localScale = new Vector3(1.2f, 1.1f, 1.2f);
            ApplyMaterial(upperShellBody, bodyMat, new Color(0.48f, 0.52f, 0.56f));

            // Thermal Lagging Insulation Bands
            for (int b = -2; b <= 2; b++)
            {
                GameObject band = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                band.name = "Lagging_Band_" + b;
                band.transform.SetParent(upperCasing.transform, false);
                band.transform.localPosition = new Vector3(0, 0.2f, b * 0.45f);
                band.transform.localRotation = Quaternion.Euler(90f, 0, 0);
                band.transform.localScale = new Vector3(1.26f, 0.05f, 1.26f);
                ApplyMaterial(band, accentMat, new Color(0.85f, 0.85f, 0.88f)); // Shiny metallic straps
            }

            // Steam Chest Inlet Manifold (attached to upper casing)
            GameObject steamChest = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            steamChest.name = "Steam_Chest_Inlet";
            steamChest.transform.SetParent(upperCasing.transform, false);
            steamChest.transform.localPosition = new Vector3(0, 0.78f, 0.6f);
            steamChest.transform.localScale = new Vector3(0.5f, 0.38f, 0.5f);
            ApplyMaterial(steamChest, accentMat, new Color(0.72f, 0.36f, 0.16f)); // Thermal orange

            // Governor Valve Stems & Red Industrial Handwheels
            CreateGovernorValve(upperCasing.transform, new Vector3(-0.5f, 0.85f, 0.6f), bodyMat, accentMat, true);
            CreateGovernorValve(upperCasing.transform, new Vector3(0.5f, 0.85f, 0.6f), bodyMat, accentMat, false);

            // Analog Dial Pressure Gauges
            CreateAnalogDialGauge(upperCasing.transform, new Vector3(0.35f, 0.88f, 0.85f), "Steam_Pressure_Gauge");

            // 4. Pedestal Journal Bearing Housings (Stationary front and rear)
            GameObject b1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            b1.name = "Pedestal_Bearing_1";
            b1.transform.SetParent(root.transform, false);
            b1.transform.localPosition = new Vector3(0, -0.05f, 1.48f);
            b1.transform.localScale = new Vector3(0.7f, 0.6f, 0.52f);
            ApplyMaterial(b1, accentMat, new Color(0.28f, 0.32f, 0.38f));

            CreateAnalogDialGauge(root.transform, new Vector3(0.38f, 0.32f, 1.48f), "Bearing1_Temp_Dial");

            GameObject b2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            b2.name = "Pedestal_Bearing_2";
            b2.transform.SetParent(root.transform, false);
            b2.transform.localPosition = new Vector3(0, -0.05f, -1.48f);
            b2.transform.localScale = new Vector3(0.7f, 0.6f, 0.52f);
            ApplyMaterial(b2, accentMat, new Color(0.28f, 0.32f, 0.38f));

            CreateAnalogDialGauge(root.transform, new Vector3(0.38f, 0.32f, -1.48f), "Bearing2_Temp_Dial");

            // 5. Electric Turning Gear Barring Motor Assembly (Rear)
            GameObject barringMotor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barringMotor.name = "Barring_Motor";
            barringMotor.transform.SetParent(root.transform, false);
            barringMotor.transform.localPosition = new Vector3(-0.65f, 0.05f, -1.48f);
            barringMotor.transform.localRotation = Quaternion.Euler(0, 0, 90f);
            barringMotor.transform.localScale = new Vector3(0.26f, 0.35f, 0.26f);
            ApplyMaterial(barringMotor, bodyMat, new Color(0.18f, 0.42f, 0.65f)); // Industrial electric motor blue

            // 6. Exhaust Diffuser Hood
            GameObject exhaust = GameObject.CreatePrimitive(PrimitiveType.Cube);
            exhaust.name = "Condenser_Exhaust_Hood";
            exhaust.transform.SetParent(root.transform, false);
            exhaust.transform.localPosition = new Vector3(0, -0.22f, -0.85f);
            exhaust.transform.localScale = new Vector3(1.35f, 0.68f, 0.72f);
            ApplyMaterial(exhaust, bodyMat, new Color(0.38f, 0.42f, 0.46f));

            // 7. Internal Spinning Rotor Shaft & Multi-Stage Bladed Discs
            GameObject rotorShaft = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rotorShaft.name = "Steam_Rotor_Shaft";
            rotorShaft.transform.SetParent(root.transform, false);
            rotorShaft.transform.localPosition = new Vector3(0, 0, 0);
            rotorShaft.transform.localRotation = Quaternion.Euler(90f, 0, 0);
            rotorShaft.transform.localScale = new Vector3(0.22f, 1.7f, 0.22f);
            ApplyMaterial(rotorShaft, bodyMat, Color.white);

            Rotation rot = rotorShaft.AddComponent<Rotation>();
            rot.RotationVector = new Vector3(0, 600f, 0);

            // 5 Stages of Impulse & Reaction Rotor Discs (Expanding towards exhaust)
            for (int i = 0; i < 5; i++)
            {
                GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                disc.name = "Stage_Disc_" + (i + 1);
                disc.transform.SetParent(rotorShaft.transform, false);
                disc.transform.localPosition = new Vector3(0, -0.65f + (i * 0.32f), 0);
                float radius = 0.52f + (i * 0.12f);
                disc.transform.localScale = new Vector3(radius, 0.045f, radius);
                ApplyMaterial(disc, accentMat, new Color(0.9f, 0.76f, 0.38f)); // Golden high-nickel blading
            }

            return root;
        }

        public static GameObject BuildHydroTurbine(Transform parent, Vector3 localPosition, Material bodyMat, Material accentMat)
        {
            GameObject root = new GameObject("Hydro_Turbine_Assembly");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPosition;

            // 1. Concrete Powerhouse Substructure Pit with Safety Stripes
            GameObject pit = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pit.name = "Hydro_Powerhouse_Pit";
            pit.transform.SetParent(root.transform, false);
            pit.transform.localPosition = new Vector3(0, -0.72f, 0);
            pit.transform.localScale = new Vector3(2.8f, 0.42f, 2.8f);
            ApplyMaterial(pit, accentMat, new Color(0.32f, 0.33f, 0.35f));

            CreateHazardStripe(pit.transform, new Vector3(0, 0.52f, 1.35f), new Vector3(2.75f, 0.04f, 0.12f));

            // Draft Tube Elbow underneath
            GameObject draftTube = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            draftTube.name = "Draft_Tube_Elbow";
            draftTube.transform.SetParent(root.transform, false);
            draftTube.transform.localPosition = new Vector3(0, -1.05f, -0.4f);
            draftTube.transform.localRotation = Quaternion.Euler(30f, 0, 0);
            draftTube.transform.localScale = new Vector3(0.95f, 0.65f, 0.95f);
            ApplyMaterial(draftTube, bodyMat, new Color(0.22f, 0.25f, 0.28f));

            // 2. Spiral Volute Scroll Case (Aquatic Blue/Cyan)
            GameObject scrollCase = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            scrollCase.name = "Spiral_Scroll_Case";
            scrollCase.transform.SetParent(root.transform, false);
            scrollCase.transform.localPosition = new Vector3(0, -0.2f, 0);
            scrollCase.transform.localScale = new Vector3(2.35f, 0.52f, 2.35f);
            ApplyMaterial(scrollCase, bodyMat, new Color(0.18f, 0.44f, 0.66f));

            // 3. High-Pressure Penstock Inlet Pipe with Flanged Main Valve
            GameObject penstock = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            penstock.name = "Penstock_Water_Inlet";
            penstock.transform.SetParent(root.transform, false);
            penstock.transform.localPosition = new Vector3(-1.38f, -0.2f, 0);
            penstock.transform.localRotation = Quaternion.Euler(0, 0, 90f);
            penstock.transform.localScale = new Vector3(0.68f, 0.65f, 0.68f);
            ApplyMaterial(penstock, bodyMat, new Color(0.18f, 0.44f, 0.66f));

            // Penstock Emergency Shutoff Valve Handwheel
            GameObject valveWheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            valveWheel.name = "Penstock_Handwheel";
            valveWheel.transform.SetParent(root.transform, false);
            valveWheel.transform.localPosition = new Vector3(-1.38f, 0.38f, 0);
            valveWheel.transform.localScale = new Vector3(0.42f, 0.05f, 0.42f);
            ApplyMaterial(valveWheel, accentMat, new Color(0.9f, 0.18f, 0.15f)); // High-visibility red valve wheel

            // 4. Stationary Stay Vanes (10 fixed structural vanes)
            for (int s = 0; s < 10; s++)
            {
                float ang = s * (360f / 10f) * Mathf.Deg2Rad;
                GameObject stay = GameObject.CreatePrimitive(PrimitiveType.Cube);
                stay.name = "Stay_Vane_" + s;
                stay.transform.SetParent(root.transform, false);
                stay.transform.localPosition = new Vector3(Mathf.Cos(ang) * 1.0f, -0.15f, Mathf.Sin(ang) * 1.0f);
                stay.transform.localRotation = Quaternion.Euler(0, -ang * Mathf.Rad2Deg, 0);
                stay.transform.localScale = new Vector3(0.06f, 0.35f, 0.28f);
                ApplyMaterial(stay, accentMat, new Color(0.28f, 0.38f, 0.46f));
            }

            // 5. Wicket Gate Ring (12 adjustable guide vanes)
            for (int w = 0; w < 12; w++)
            {
                float angle = w * (360f / 12f) * Mathf.Deg2Rad;
                GameObject gate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                gate.name = "Wicket_Gate_" + w;
                gate.transform.SetParent(root.transform, false);
                gate.transform.localPosition = new Vector3(Mathf.Cos(angle) * 0.78f, 0.12f, Mathf.Sin(angle) * 0.78f);
                gate.transform.localRotation = Quaternion.Euler(0, -angle * Mathf.Rad2Deg + 25f, 0);
                gate.transform.localScale = new Vector3(0.06f, 0.28f, 0.22f);
                ApplyMaterial(gate, accentMat, new Color(0.85f, 0.65f, 0.22f)); // Bronze vanes
            }

            // Dual Hydraulic Servo Actuator Cylinders for Wicket Gate Control
            CreateHydroServo(root.transform, new Vector3(0.85f, 0.22f, 0.45f), 35f);
            CreateHydroServo(root.transform, new Vector3(-0.85f, 0.22f, -0.45f), 215f);

            // 6. Vertical Generator Shaft
            GameObject shaft = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            shaft.name = "Hydro_Vertical_Shaft";
            shaft.transform.SetParent(root.transform, false);
            shaft.transform.localPosition = new Vector3(0, 0.52f, 0);
            shaft.transform.localScale = new Vector3(0.32f, 0.85f, 0.32f);
            ApplyMaterial(shaft, bodyMat, Color.white);

            Rotation shaftRot = shaft.AddComponent<Rotation>();
            shaftRot.RotationVector = new Vector3(0, 360f, 0);

            // 7. Submerged Francis Hydro Runner Crown (Red anti-cavitation stainless)
            GameObject runner = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            runner.name = "Francis_Runner_Crown";
            runner.transform.SetParent(shaft.transform, false);
            runner.transform.localPosition = new Vector3(0, -0.68f, 0);
            runner.transform.localScale = new Vector3(1.15f, 0.26f, 1.15f);
            ApplyMaterial(runner, accentMat, new Color(0.92f, 0.22f, 0.22f));

            // Runner Curved Blades
            for (int rb = 0; rb < 8; rb++)
            {
                float a = rb * (360f / 8f) * Mathf.Deg2Rad;
                GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
                blade.name = "Runner_Blade_" + rb;
                blade.transform.SetParent(runner.transform, false);
                blade.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.48f, -0.1f, Mathf.Sin(a) * 0.48f);
                blade.transform.localRotation = Quaternion.Euler(20f, -a * Mathf.Rad2Deg + 45f, 0);
                blade.transform.localScale = new Vector3(0.06f, 0.25f, 0.32f);
                ApplyMaterial(blade, accentMat, new Color(0.88f, 0.2f, 0.2f));
            }

            // 8. Top Generator Housing Dome (Separable in cutaway view)
            GameObject genDome = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            genDome.name = "Synchronous_Generator_Dome";
            genDome.transform.SetParent(root.transform, false);
            genDome.transform.localPosition = new Vector3(0, 1.25f, 0);
            genDome.transform.localScale = new Vector3(1.25f, 0.42f, 1.25f);
            ApplyMaterial(genDome, bodyMat, new Color(0.22f, 0.26f, 0.32f));

            // Top Exciter Hat
            GameObject exciter = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            exciter.name = "Brushless_Exciter_Dome";
            exciter.transform.SetParent(genDome.transform, false);
            exciter.transform.localPosition = new Vector3(0, 0.75f, 0);
            exciter.transform.localScale = new Vector3(0.55f, 0.35f, 0.55f);
            ApplyMaterial(exciter, accentMat, new Color(0.35f, 0.4f, 0.48f));

            return root;
        }

        public static GameObject BuildWindTurbine(Transform parent, Vector3 localPosition, Material bodyMat, Material accentMat)
        {
            GameObject root = new GameObject("Wind_Turbine_Assembly");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = localPosition;

            // 1. Concrete Gravity Foundation with Safety Border
            GameObject foundation = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            foundation.name = "Wind_Foundation";
            foundation.transform.SetParent(root.transform, false);
            foundation.transform.localPosition = new Vector3(0, -0.8f, 0);
            foundation.transform.localScale = new Vector3(2.0f, 0.16f, 2.0f);
            ApplyMaterial(foundation, accentMat, new Color(0.38f, 0.39f, 0.41f));

            // 2. Tubular Steel Tower with Access Door
            GameObject tower = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tower.name = "Steel_Tubular_Tower";
            tower.transform.SetParent(root.transform, false);
            tower.transform.localPosition = new Vector3(0, 0.32f, 0);
            tower.transform.localScale = new Vector3(0.38f, 1.25f, 0.38f);
            ApplyMaterial(tower, bodyMat, new Color(0.92f, 0.93f, 0.95f));

            // Tower Base Access Door & Electrical Cabinet
            GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = "Tower_Access_Door";
            door.transform.SetParent(root.transform, false);
            door.transform.localPosition = new Vector3(0, -0.45f, 0.21f);
            door.transform.localScale = new Vector3(0.18f, 0.35f, 0.05f);
            ApplyMaterial(door, accentMat, new Color(0.25f, 0.28f, 0.32f));

            // 3. Nacelle Bedplate Frame
            GameObject nacelleBed = GameObject.CreatePrimitive(PrimitiveType.Cube);
            nacelleBed.name = "Nacelle_Bedplate";
            nacelleBed.transform.SetParent(root.transform, false);
            nacelleBed.transform.localPosition = new Vector3(0, 1.42f, -0.2f);
            nacelleBed.transform.localScale = new Vector3(0.56f, 0.15f, 1.25f);
            ApplyMaterial(nacelleBed, accentMat, new Color(0.3f, 0.32f, 0.36f));

            // 4. Internal Drivetrain Components (Visible when canopy lifts!)
            // Main Low-Speed Shaft & Pillow Bearing Block
            GameObject pillowBlock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillowBlock.name = "Main_Bearing_Pillow_Block";
            pillowBlock.transform.SetParent(root.transform, false);
            pillowBlock.transform.localPosition = new Vector3(0, 1.55f, 0.22f);
            pillowBlock.transform.localScale = new Vector3(0.42f, 0.35f, 0.25f);
            ApplyMaterial(pillowBlock, accentMat, new Color(0.24f, 0.28f, 0.34f));

            // 3-Stage Planetary Speed-Up Gearbox (1:110)
            GameObject gearbox = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            gearbox.name = "Planetary_Gearbox_Housing";
            gearbox.transform.SetParent(root.transform, false);
            gearbox.transform.localPosition = new Vector3(0, 1.55f, -0.05f);
            gearbox.transform.localRotation = Quaternion.Euler(90f, 0, 0);
            gearbox.transform.localScale = new Vector3(0.45f, 0.38f, 0.45f);
            ApplyMaterial(gearbox, accentMat, new Color(0.28f, 0.45f, 0.65f)); // Industrial gearbox teal/blue

            // High-Speed Mechanical Disc Brake Rotor & Calipers
            GameObject brakeDisc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            brakeDisc.name = "Disc_Brake_Rotor";
            brakeDisc.transform.SetParent(root.transform, false);
            brakeDisc.transform.localPosition = new Vector3(0, 1.55f, -0.32f);
            brakeDisc.transform.localRotation = Quaternion.Euler(90f, 0, 0);
            brakeDisc.transform.localScale = new Vector3(0.32f, 0.025f, 0.32f);
            ApplyMaterial(brakeDisc, accentMat, new Color(0.85f, 0.85f, 0.88f));

            GameObject caliper = GameObject.CreatePrimitive(PrimitiveType.Cube);
            caliper.name = "Hydraulic_Brake_Caliper";
            caliper.transform.SetParent(root.transform, false);
            caliper.transform.localPosition = new Vector3(0.14f, 1.62f, -0.32f);
            caliper.transform.localScale = new Vector3(0.08f, 0.12f, 0.08f);
            ApplyMaterial(caliper, accentMat, new Color(0.9f, 0.7f, 0.1f)); // Gold caliper

            // High-Speed Permanent Magnet Generator (PMSG)
            GameObject generator = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            generator.name = "HighSpeed_PMSG_Generator";
            generator.transform.SetParent(root.transform, false);
            generator.transform.localPosition = new Vector3(0, 1.55f, -0.58f);
            generator.transform.localRotation = Quaternion.Euler(90f, 0, 0);
            generator.transform.localScale = new Vector3(0.42f, 0.38f, 0.42f);
            ApplyMaterial(generator, bodyMat, new Color(0.22f, 0.25f, 0.3f));

            // 5. Separable Nacelle Canopy Enclosure (Slides back in cutaway mode)
            GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            canopy.name = "Nacelle_Canopy";
            canopy.transform.SetParent(root.transform, false);
            canopy.transform.localPosition = new Vector3(0, 1.62f, -0.2f);
            canopy.transform.localScale = new Vector3(0.58f, 0.48f, 1.25f);
            ApplyMaterial(canopy, bodyMat, new Color(0.92f, 0.94f, 0.96f)); // Aerodynamic clean white

            // Rear Weather Mast & 3-Cup Spinning Anemometer on top of nacelle
            GameObject mast = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            mast.name = "Anemometer_Mast";
            mast.transform.SetParent(canopy.transform, false);
            mast.transform.localPosition = new Vector3(0, 0.65f, -0.42f);
            mast.transform.localScale = new Vector3(0.06f, 0.28f, 0.06f);
            ApplyMaterial(mast, accentMat, Color.yellow);

            GameObject anemometerHub = new GameObject("Anemometer_Hub");
            anemometerHub.transform.SetParent(mast.transform, false);
            anemometerHub.transform.localPosition = new Vector3(0, 0.52f, 0);
            Rotation anRot = anemometerHub.AddComponent<Rotation>();
            anRot.RotationVector = new Vector3(0, 420f, 0); // Fast spinning wind sensor

            for (int cup = 0; cup < 3; cup++)
            {
                float a = cup * 120f * Mathf.Deg2Rad;
                GameObject cupArm = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cupArm.transform.SetParent(anemometerHub.transform, false);
                cupArm.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.4f, 0, Mathf.Sin(a) * 0.4f);
                cupArm.transform.localScale = new Vector3(0.6f, 0.06f, 0.06f);
                ApplyMaterial(cupArm, accentMat, Color.yellow);
            }

            // 6. Rotor Hub & Nose Spinner Cone
            GameObject rotorHub = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rotorHub.name = "Rotor_Hub_Spinner";
            rotorHub.transform.SetParent(root.transform, false);
            rotorHub.transform.localPosition = new Vector3(0, 1.55f, 0.48f);
            rotorHub.transform.localScale = new Vector3(0.48f, 0.48f, 0.58f);
            ApplyMaterial(rotorHub, bodyMat, new Color(0.88f, 0.9f, 0.94f));

            Rotation hubRot = rotorHub.AddComponent<Rotation>();
            hubRot.RotationVector = new Vector3(0, 0, -120f);

            // 7. Three Aerodynamic Composite Rotor Blades with Pitch Twist & Winglets
            for (int b = 0; b < 3; b++)
            {
                float angle = b * 120f;
                GameObject bladeRoot = new GameObject("Blade_Root_" + (b + 1));
                bladeRoot.transform.SetParent(rotorHub.transform, false);
                bladeRoot.transform.localPosition = Vector3.zero;
                bladeRoot.transform.localRotation = Quaternion.Euler(0, 0, angle);

                // Blade Main Aerofoil Body
                GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
                blade.name = "Aerofoil_Blade";
                blade.transform.SetParent(bladeRoot.transform, false);
                blade.transform.localPosition = new Vector3(0, 1.35f, 0);
                blade.transform.localRotation = Quaternion.Euler(0, 14f, 0); // Pitch angle twist
                blade.transform.localScale = new Vector3(0.11f, 2.35f, 0.045f);
                ApplyMaterial(blade, bodyMat, new Color(0.96f, 0.97f, 0.99f));

                // Red Aviation Warning Tip
                GameObject tip = GameObject.CreatePrimitive(PrimitiveType.Cube);
                tip.name = "Aviation_Warning_Tip";
                tip.transform.SetParent(blade.transform, false);
                tip.transform.localPosition = new Vector3(0, 0.43f, 0);
                tip.transform.localScale = new Vector3(1.08f, 0.15f, 1.08f);
                ApplyMaterial(tip, accentMat, new Color(0.92f, 0.15f, 0.15f));

                // Aerodynamic Winglet (upturned tip)
                GameObject winglet = GameObject.CreatePrimitive(PrimitiveType.Cube);
                winglet.name = "Blade_Tip_Winglet";
                winglet.transform.SetParent(tip.transform, false);
                winglet.transform.localPosition = new Vector3(0.08f, 0.45f, 0);
                winglet.transform.localRotation = Quaternion.Euler(0, 0, -35f);
                winglet.transform.localScale = new Vector3(0.06f, 0.22f, 0.06f);
                ApplyMaterial(winglet, accentMat, new Color(0.92f, 0.15f, 0.15f));
            }

            return root;
        }

        // ================= HELPER UTILITIES =================
        private static void CreateHazardStripe(Transform parent, Vector3 localPos, Vector3 scale)
        {
            GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stripe.name = "Hazard_Border";
            stripe.transform.SetParent(parent, false);
            stripe.transform.localPosition = localPos;
            stripe.transform.localScale = scale;
            ApplyMaterial(stripe, null, new Color(0.95f, 0.8f, 0.05f)); // Industrial caution yellow
        }

        private static void CreateGovernorValve(Transform parent, Vector3 localPos, Material bodyMat, Material accentMat, bool isLeft)
        {
            GameObject pipe = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pipe.name = isLeft ? "Governor_Valve_Left" : "Governor_Valve_Right";
            pipe.transform.SetParent(parent, false);
            pipe.transform.localPosition = localPos;
            pipe.transform.localRotation = Quaternion.Euler(0, 0, 90f);
            pipe.transform.localScale = new Vector3(0.24f, 0.28f, 0.24f);
            ApplyMaterial(pipe, accentMat, new Color(0.6f, 0.3f, 0.15f));

            // Handwheel on top
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = "Valve_Handwheel";
            wheel.transform.SetParent(pipe.transform, false);
            wheel.transform.localPosition = new Vector3(0, isLeft ? -0.8f : 0.8f, 0);
            wheel.transform.localScale = new Vector3(0.38f, 0.06f, 0.38f);
            ApplyMaterial(wheel, null, new Color(0.9f, 0.18f, 0.15f)); // Safety red
        }

        private static void CreateAnalogDialGauge(Transform parent, Vector3 localPos, string name)
        {
            GameObject gauge = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            gauge.name = name;
            gauge.transform.SetParent(parent, false);
            gauge.transform.localPosition = localPos;
            gauge.transform.localRotation = Quaternion.Euler(90f, 0, 0);
            gauge.transform.localScale = new Vector3(0.14f, 0.035f, 0.14f);
            ApplyMaterial(gauge, null, Color.white); // White gauge dial face
        }

        private static void CreateHydroServo(Transform parent, Vector3 localPos, float angleY)
        {
            GameObject servo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            servo.name = "Hydraulic_Servo_Cylinder";
            servo.transform.SetParent(parent, false);
            servo.transform.localPosition = localPos;
            servo.transform.localRotation = Quaternion.Euler(0, angleY, 90f);
            servo.transform.localScale = new Vector3(0.14f, 0.35f, 0.14f);
            ApplyMaterial(servo, null, new Color(0.3f, 0.35f, 0.42f));
        }

        public static void ApplyMaterial(GameObject obj, Material mat, Color fallbackColor)
        {
            MeshRenderer mr = obj.GetComponent<MeshRenderer>();
            if (mr == null) return;

            if (mat != null)
            {
                mr.material = new Material(mat);
                mr.material.color = fallbackColor;
            }
            else
            {
                Shader s = Shader.Find("Standard");
                if (s == null) s = Shader.Find("Mobile/Diffuse");
                if (s == null) s = Shader.Find("Diffuse");
                if (s != null)
                {
                    Material m = new Material(s);
                    m.color = fallbackColor;
                    if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0.85f);
                    if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.65f);
                    mr.material = m;
                }
            }
        }
    }
}
