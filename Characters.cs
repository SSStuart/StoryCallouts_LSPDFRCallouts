
using LSPD_First_Response;
using LSPD_First_Response.Engine.Scripting.Entities;
using LSPD_First_Response.Mod.API;
using Rage;
using Rage.Native;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace StoryCallouts
{
    public class CharacterDefinition
    {
        public string Model { get; }
        public string Forename { get; }
        public string Surname { get; }
        public Gender Gender { get; }
        public DateTime Birthdate { get; }

        private readonly List<string> PedModels = new List<string>() {
            "g_m_y_azteca_01",
            "g_m_y_famfor_01",
            "g_m_y_korean_02",
            "g_m_y_lost_03",
            "g_m_y_mexgoon_02",
            "g_m_y_pologoon_01",
            "g_m_y_salvagoon_01",
            "g_f_y_ballas_01",
            "g_f_y_families_01",
            "g_f_y_vagos_01",
        };



        public CharacterDefinition(string model, string forename, string surname, Gender gender, DateTime birthdate)
        {
            Model = model;
            Forename = forename;
            Surname = surname;
            Gender = gender;
            Birthdate = birthdate;
        }
        public Ped Create(Vector3 postion, int heading, string callout, bool blockPermanentEvents = true)
        {
            if (!Settings.useStoryModeCharacters)
            {
                Ped randomPed = new Ped((callout == "ThePaletoScore" && Forename != "Franklin" ? "mp_m_freemode_01" : PedModels[MathHelper.GetRandomInteger(PedModels.Count)]), postion, heading)
                {
                    IsPersistent = true,
                    BlockPermanentEvents = blockPermanentEvents,
                    Health = (int)(200 * Settings.healthMultiplier)
                };
                if (callout == "ThePaletoScore" && Forename != "Franklin")
                {
                    randomPed.SetVariation(0, MathHelper.GetRandomInteger(0, 16), 0);
                    randomPed.SetVariation(1, 122, 0);
                    randomPed.SetVariation(3, 1, 0);
                    randomPed.SetVariation(4, 84, 0);
                    randomPed.SetVariation(6, 25, 0);
                    randomPed.SetVariation(8, 97, 0);
                    randomPed.SetVariation(11, 320, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(randomPed, 0, 123, 0, true, 0);
                }
                if (Settings.disablePedRagdollWhenShot)
                    NativeFunction.Natives.SET_PED_CONFIG_FLAG(randomPed, 107, true);
                if (Settings.disableHeadShots)
                    NativeFunction.Natives.SET_PED_SUFFERS_CRITICAL_HITS(randomPed, false);

                return randomPed;
            }
            Ped character = new Ped(Model, postion, heading)
            {
                IsPersistent = true,
                BlockPermanentEvents = blockPermanentEvents,
                Health = (int)(200 * Settings.healthMultiplier)
            };
            if (Settings.disablePedRagdollWhenShot)
                NativeFunction.Natives.SET_PED_CONFIG_FLAG(character, 107, true);
            if (Settings.disableHeadShots)
                NativeFunction.Natives.SET_PED_SUFFERS_CRITICAL_HITS(character, false);

            Functions.SetPersonaForPed(character, new Persona(Forename, Surname, Gender, Birthdate, Model));

            // Set model variations
            character.ResetVariation();
            switch (callout, Forename)
            {
                // PROLOGUE
                case ("Prologue", "Michael"):
                    character.SetVariation(0, 0, 3);
                    character.SetVariation(2, 5, 0);
                    character.SetVariation(3, 31, 0);
                    character.SetVariation(4, 26, 0);
                    character.SetVariation(5, 5, 0);
                    character.SetVariation(6, 14, 0);
                    character.SetVariation(9, 12, 0);
                    break;
                case ("Prologue", "Trevor"):
                    character.SetVariation(0, 0, 5);
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 9, 0);
                    character.SetVariation(4, 9, 0);
                    character.SetVariation(5, 4, 0);
                    character.SetVariation(6, 12, 0);
                    character.SetVariation(8, 13, 0);
                    character.SetVariation(9, 1, 0);
                    break;
                case ("Prologue", "Brad"):
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(9, 1, 0);
                    break;

                // FRANKLIN AND LAMAR
                case ("FranklinAndLamar", "Franklin"):
                    character.SetVariation(0, 0, 5);
                    character.SetVariation(1, 3, 0);
                    character.SetVariation(2, 2, 0);
                    character.SetVariation(3, 7, 10);
                    character.SetVariation(4, 20, 8);
                    character.SetVariation(6, 6, 5);
                    character.SetVariation(8, 14, 0);
                    break;
                case ("FranklinAndLamar", "Lamar"):
                    character.SetVariation(5, 2, 0);
                    break;

                // FATHER/SON
                case ("FatherSon", "Michael"):
                    character.SetVariation(3, 8, 0);
                    character.SetVariation(4, 28, 1);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(11, 2, 0);
                    break;
                case ("FatherSon", "Franklin"):
                    character.SetVariation(0, 0, 5);
                    character.SetVariation(1, 3, 0);
                    character.SetVariation(2, 2, 0);
                    character.SetVariation(3, 8, 2);
                    character.SetVariation(4, 8, 0);
                    character.SetVariation(6, 11, 0);
                    character.SetVariation(8, 14, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 16, 0, true, 0);
                    break;
                case ("FatherSon", "James"):
                    character.SetVariation(2, 1, 0);
                    break;

                // THE LONG STRETCH
                case ("TheLongStretch", "Franklin"):
                    character.SetVariation(3, 17, 2);
                    character.SetVariation(4, 8, 0);
                    character.SetVariation(6, 11, 0);
                    character.SetVariation(8, 14, 0);
                    break;
                case ("TheLongStretch", "Lamar"):
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(2, 2, 0);
                    character.SetVariation(3, 2, 2);
                    character.SetVariation(4, 5, 0);
                    character.SetVariation(6, 1, 0);
                    break;

                // THE JEWEL STORE JOB
                case ("TheJewelStoreJob", "Franklin"):
                    character.SetVariation(0, 0, 5);
                    character.SetVariation(1, 3, 0);
                    character.SetVariation(2, 2, 0);
                    character.SetVariation(3, 18, 0);
                    character.SetVariation(4, 15, 0);
                    character.SetVariation(5, 4, 0);
                    character.SetVariation(6, 8, 1);
                    character.SetVariation(8, 14, 0);
                    character.SetVariation(9, 6, 0);
                    character.SetVariation(11, 5, 0);
                    break;
                case ("TheJewelStoreJob", "Eddie"):
                    character.SetVariation(3, 4, 2);
                    character.SetVariation(4, 3, 2);
                    character.SetVariation(8, 1, 0);
                    character.SetVariation(9, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 3, 0, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheJewelStoreJob", "Karim"):
                    character.SetVariation(0, 1, 0);
                    character.SetVariation(3, 4, 2);
                    character.SetVariation(4, 3, 2);
                    character.SetVariation(8, 1, 0);
                    character.SetVariation(9, 1, 0);
                    character.SetVariation(10, 1, 0);
                    break;
                case ("TheJewelStoreJob", "Gustavo"):
                    character.SetVariation(0, 4, 0);
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 5, 0);
                    character.SetVariation(4, 5, 0);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(9, 4, 0);
                    character.SetVariation(10, 1, 0);
                    break;
                case ("TheJewelStoreJob", "Patrick"):
                    character.SetVariation(0, 5, 0);
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 5, 0);
                    character.SetVariation(4, 5, 0);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(9, 4, 0);
                    character.SetVariation(10, 1, 0);
                    break;
                case ("TheJewelStoreJob", "Michael"):
                    character.SetVariation(0, 0, 2);
                    character.SetVariation(1, 3, 0);
                    character.SetVariation(2, 3, 0);
                    character.SetVariation(3, 0, 3);
                    character.SetVariation(4, 0, 3);
                    character.SetVariation(5, 8, 0);
                    character.SetVariation(11, 1, 0);
                    break;
                case ("TheJewelStoreJob", "Norm"):
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 5, 0);
                    character.SetVariation(4, 5, 0);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(10, 1, 0);
                    break;

                // DEAD MAN WALKING
                case ("DeadManWalking", "Michael"):
                    character.SetVariation(0, 0, 2);
                    character.SetVariation(1, 3, 0);
                    character.SetVariation(2, 3, 0);
                    character.SetVariation(3, 19, 0);
                    break;

                // SCOUTING THE PORT
                case ("ScoutingThePort", "Trevor"):
                    character.SetVariation(3, 5, 0);
                    character.SetVariation(4, 5, 0);
                    character.SetVariation(5, 2, 0);
                    character.SetVariation(6, 5, 0);
                    character.SetVariation(8, 4, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 7, 0, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 1, 2, 0, true, 0);
                    break;
                case ("ScoutingThePort", "Floyd"):
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 1, 0);
                    character.SetVariation(4, 1, 0);
                    character.SetVariation(5, 1, 0);
                    break;

                // THE HOTEL ASSASSINATION
                case ("TheHotelAssassination", "Franklin"):
                    character.SetVariation(3, 13, 0);
                    character.SetVariation(4, 8, 0);
                    character.SetVariation(8, 14, 0);
                    break;

                // HOOD SAFARI
                case ("HoodSafari", "Franklin"):
                    character.SetVariation(3, 13, 2);
                    character.SetVariation(4, 8, 0);
                    character.SetVariation(6, 6, 0);
                    character.SetVariation(8, 14, 0);
                    break;
                case ("HoodSafari", "Trevor"):
                    character.SetVariation(3, 0, 2);
                    character.SetVariation(4, 18, 0);
                    character.SetVariation(6, 1, 0);
                    break;
                case ("HoodSafari", "Lamar"):
                    character.SetVariation(3, 2, 1);
                    character.SetVariation(4, 5, 0);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(9, 1, 0);
                    character.SetVariation(10, 1, 2);
                    break;

                // BLITZ PLAY
                case ("BlitzPlay", "Michael"):
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 12, 4);
                    character.SetVariation(4, 11, 4);
                    character.SetVariation(6, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 19, 1, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("BlitzPlay", "Franklin"):
                    character.SetVariation(2, 4, 0);
                    character.SetVariation(3, 1, 3);
                    character.SetVariation(4, 1, 3);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(8, 14, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 13, 1, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("BlitzPlay", "Trevor"):
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 5, 4);
                    character.SetVariation(4, 5, 4);
                    character.SetVariation(6, 5, 0);
                    character.SetVariation(8, 14, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 19, 0, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;

                // THE PALETO SCORE
                case ("ThePaletoScore", "Michael"):
                    character.SetVariation(3, 5, 0);
                    character.SetVariation(4, 5, 0);
                    character.SetVariation(5, 1, 0);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(8, 5, 0);
                    character.SetVariation(9, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 26, 0, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("ThePaletoScore", "Franklin"):
                    character.SetVariation(3, 16, 0);
                    character.SetVariation(4, 16, 0);
                    character.SetVariation(5, 4, 0);
                    character.SetVariation(6, 5, 0);
                    character.SetVariation(8, 14, 0);
                    break;
                case ("ThePaletoScore", "Trevor"):
                    character.SetVariation(3, 2, 0);
                    character.SetVariation(4, 2, 0);
                    character.SetVariation(5, 1, 0);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(8, 2, 0);
                    character.SetVariation(9, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 24, 0, true, 0);
                    break;
                case ("ThePaletoScore", "Gustavo"):
                    character.SetVariation(0, 4, 0);
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 1, 0);
                    character.SetVariation(4, 1, 0);
                    character.SetVariation(6, 4, 0);
                    character.SetVariation(9, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 5, 0, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("ThePaletoScore", "Norm"):
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 1, 0);
                    character.SetVariation(4, 1, 0);
                    character.SetVariation(6, 4, 0);
                    character.SetVariation(9, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 5, 0, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("ThePaletoScore", "Daryl"):
                    character.SetVariation(0, 2, 0);
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 1, 0);
                    character.SetVariation(4, 1, 0);
                    character.SetVariation(6, 4, 0);
                    character.SetVariation(8, 2, 0);
                    character.SetVariation(9, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 5, 0, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("ThePaletoScore", "Chef"):
                    character.SetVariation(0, 6, 0);
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 1, 0);
                    character.SetVariation(4, 1, 0);
                    character.SetVariation(6, 4, 0);
                    character.SetVariation(9, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 5, 0, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;

                // PACK MAN
                case ("PackMan", "Franklin"):
                    character.SetVariation(3, 13, 0);
                    character.SetVariation(4, 8, 0);
                    character.SetVariation(8, 14, 0);
                    break;
                case ("PackMan", "Trevor"):
                    character.SetVariation(4, 18, 1);
                    character.SetVariation(6, 1, 0);
                    break;
                case ("PackMan", "Lamar"):
                    character.SetVariation(5, 2, 0);
                    break;

                // THE BUREAU RAID
                case ("TheBureauRaid", "Michael"):
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 4, 0);
                    character.SetVariation(4, 4, 0);
                    character.SetVariation(5, 6, 0);
                    character.SetVariation(6, 4, 0);
                    character.SetVariation(8, 23, 0);
                    character.SetVariation(9, 3, 0);
                    break;
                case ("TheBureauRaid", "Franklin"):
                    character.SetVariation(0, 0, 1);
                    character.SetVariation(2, 5, 0);
                    character.SetVariation(3, 16, 0);
                    character.SetVariation(4, 16, 0);
                    character.SetVariation(5, 4, 0);
                    character.SetVariation(6, 5, 0);
                    character.SetVariation(8, 14, 0);
                    character.SetVariation(9, 2, 0);
                    break;
                case ("TheBureauRaid", "Gustavo"):
                    character.SetVariation(0, 4, 0);
                    character.SetVariation(3, 8, 0);
                    character.SetVariation(4, 8, 0);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(8, 7, 0);
                    character.SetVariation(9, 2, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBureauRaid", "Hugh"):
                    character.SetVariation(0, 3, 0);
                    character.SetVariation(3, 8, 0);
                    character.SetVariation(4, 8, 0);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(8, 7, 0);
                    character.SetVariation(9, 2, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBureauRaid", "Norm"):
                    character.SetVariation(3, 8, 0);
                    character.SetVariation(4, 8, 0);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(8, 7, 0);
                    character.SetVariation(9, 2, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBureauRaid", "Daryl"):
                    character.SetVariation(0, 2, 0);
                    character.SetVariation(3, 8, 0);
                    character.SetVariation(4, 8, 0);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(8, 7, 0);
                    character.SetVariation(9, 2, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBureauRaid", "Eddie"):
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 2, 0);
                    character.SetVariation(4, 3, 2);
                    character.SetVariation(8, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBureauRaid", "Karim"):
                    character.SetVariation(0, 1, 0);
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 2, 0);
                    character.SetVariation(4, 3, 2);
                    character.SetVariation(8, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;

                // THE BIG SCORE
                case ("TheBigScoreSubtle", "Michael"):
                    character.SetVariation(3, 11, 0);
                    character.SetVariation(4, 10, 0);
                    character.SetVariation(6, 17, 0);
                    character.SetVariation(8, 8, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 5, 0, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBigScoreSubtle", "Trevor"):
                    character.SetVariation(3, 8, 0);
                    character.SetVariation(4, 8, 0);
                    character.SetVariation(6, 15, 0);
                    character.SetVariation(8, 7, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 6, 0, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBigScoreSubtle", "Franklin"):
                    character.SetVariation(3, 16, 0);
                    character.SetVariation(4, 16, 0);
                    character.SetVariation(5, 4, 0);
                    character.SetVariation(6, 5, 0);
                    character.SetVariation(8, 14, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBigScoreSubtle", "Eddie"):
                    character.SetVariation(3, 1, 0);
                    character.SetVariation(4, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 0, 0, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBigScoreSubtle", "Karim"):
                    character.SetVariation(0, 1, 0);
                    character.SetVariation(3, 1, 0);
                    character.SetVariation(4, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 0, 0, 0, true, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;

                case ("TheBigScoreLoud", "Michael"):
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 0, 2);
                    character.SetVariation(4, 0, 2);
                    character.SetVariation(5, 7, 0);
                    character.SetVariation(10, 11, 3);
                    character.SetVariation(11, 1, 0);
                    break;
                case ("TheBigScoreLoud", "Franklin"):
                    character.SetVariation(2, 4, 0);
                    character.SetVariation(3, 18, 4);
                    character.SetVariation(4, 15, 4);
                    character.SetVariation(5, 4, 0);
                    character.SetVariation(6, 10, 0);
                    character.SetVariation(8, 14, 0);
                    character.SetVariation(10, 8, 3);
                    character.SetVariation(11, 5, 0);
                    break;
                case ("TheBigScoreLoud", "Gustavo"):
                    character.SetVariation(0, 4, 0);
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(3, 5, 2);
                    character.SetVariation(4, 5, 2);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBigScoreLoud", "Karl"):
                    character.SetVariation(0, 1, 0);
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(3, 5, 2);
                    character.SetVariation(4, 5, 2);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBigScoreLoud", "Hugh"):
                    character.SetVariation(0, 3, 0);
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(3, 5, 2);
                    character.SetVariation(4, 5, 2);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBigScoreLoud", "Norm"):
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(3, 5, 2);
                    character.SetVariation(4, 5, 2);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBigScoreLoud", "Daryl"):
                    character.SetVariation(0, 2, 0);
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(3, 5, 2);
                    character.SetVariation(4, 5, 2);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheBigScoreLoud", "Chef"):
                    character.SetVariation(0, 6, 0);
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(3, 5, 2);
                    character.SetVariation(4, 5, 2);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(10, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;

                // THE THIRD WAY
                case ("TheThirdWay", "Michael"):
                    character.SetVariation(3, 22, 0);
                    character.SetVariation(4, 20, 0);
                    character.SetVariation(6, 1, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheThirdWay", "Franklin"):
                    character.SetVariation(3, 18, 4);
                    character.SetVariation(4, 15, 4);
                    character.SetVariation(6, 10, 0);
                    character.SetVariation(8, 14, 0);
                    character.SetVariation(11, 5, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheThirdWay", "Trevor"):
                    character.SetVariation(6, 10, 0);
                    NativeFunction.Natives.SET_PED_PROP_INDEX(character, 2, 0, 0, true, 0);
                    break;
                case ("TheThirdWay", "Lamar"):
                    character.SetVariation(5, 2, 0);
                    break;

                // PAPARAZZO - THE MELTDOWN
                case ("Paparazzo_TheMeltdown", "Poppy"):
                    character.SetVariation(4, 0, 0);
                    break;

                // RANDOM EVENT - GETAWAY DRIVER
                case ("RE_GetawayDriver", "Patrick"):
                    character.SetVariation(0, 5, 0);
                    character.SetVariation(1, 1, 0);
                    character.SetVariation(2, 1, 0);
                    character.SetVariation(3, 6, 0);
                    character.SetVariation(4, 6, 2);
                    character.SetVariation(6, 1, 0);
                    character.SetVariation(10, 1, 0);
                    break;

                default:
                    if (Settings.debug)
                        Game.DisplayNotification("NO VARIATIONS DEFINED FOR " + Forename);
                    break;
            }

            return character;
        }
    }

    public static class Characters
    {
        public static readonly CharacterDefinition Michael =
            new CharacterDefinition("player_zero", "Michael", "De Santa", Gender.Male, new DateTime(1962, 3, 1));

        public static readonly CharacterDefinition Franklin =
            new CharacterDefinition("player_one", "Franklin", "Clinton", Gender.Male, new DateTime(1988, 7, 28));

        public static readonly CharacterDefinition Trevor =
            new CharacterDefinition("player_two", "Trevor", "Philips", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Jimmy =
            new CharacterDefinition("ig_jimmydisanto", "James", "De Santa", Gender.Male, new DateTime(1993, 8, 23));

        public static readonly CharacterDefinition Brad =
            new CharacterDefinition("ig_brad", "Bradley", "Snider", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Lamar =
            new CharacterDefinition("ig_lamardavis", "Lamar", "Davis", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Stretch =
            new CharacterDefinition("ig_stretch", "Harold", "Joseph", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Eddie =
            new CharacterDefinition("hc_driver", "Eddie", "Toh", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Karim =
            new CharacterDefinition("hc_driver", "Karim", "Denz", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Gustavo =
            new CharacterDefinition("hc_gunman", "Gustavo", "Mota", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Patrick =
            new CharacterDefinition("hc_gunman", "Patrick", "McReary", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Norm =
            new CharacterDefinition("hc_gunman", "Norm", "Richards", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Paige =
            new CharacterDefinition("ig_paige", "Paige", "Harris", Gender.Female, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Christian =
            new CharacterDefinition("hc_hacker", "Christian", "Feltz", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Rickie =
            new CharacterDefinition("ig_lifeinvad_01", "Rickie", "Lukens", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition MCClip =
            new CharacterDefinition("ig_claypain", "Curtis", "Cray", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Daryl =
            new CharacterDefinition("hc_gunman", "Daryl", "Johns", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Chef =
            new CharacterDefinition("hc_gunman", "Chef", "White", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Molly =
            new CharacterDefinition("ig_molly", "Molly", "Schultz", Gender.Female, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Hugh =
            new CharacterDefinition("hc_gunman", "Hugh", "Welsh", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Karl =
            new CharacterDefinition("hc_gunman", "Karl", "Abolaji", Gender.Male, new DateTime(1, 1, 1));

        public static readonly CharacterDefinition Poppy =
            new CharacterDefinition("u_f_y_poppymich", "Poppy", "Mitchell", Gender.Female, new DateTime(1989, 5, 8));

        public static readonly CharacterDefinition Floyd =
            new CharacterDefinition("ig_floyd", "Floyd", "Hebert", Gender.Male, new DateTime(1, 1, 1));
    }



    public class VehicleDefinition
    {
        public string Model { get; }
        public Color PrimaryColor { get; }
        public Color SecondaryColor { get; }
        public Color PearlescentColor { get; }
        public string Plate { get; }
        private readonly string _ownerName;

        private readonly List<string> VehicleModels = new List<string>()
        {
            "ISSI2",
            "PRAIRIE",
            "ASTEROPE",
            "EMPEROR",
            "FUGITIVE",
            "INTRUDER",
            "PRIMO",
            "SCHAFTER2",
            "STANIER",
            "TAILGATER",
            "BALLER",
            "BALLER2",
            "BALLER3",
            "CAVALCADE",
            "GRESLEY",
            "HUNTLEY",
            "LANDSTALKER",
            "SEMINOLE",
            "XLS",
            "EXEMPLAR",
            "JACKAL",
            "ZION",
            "BUCCANEER",
            "DOMINATOR",
            "FACTION",
            "GREENWOOD",
            "PHOENIX",
            "STALION",
            "VIRGO",
            "MONROE",
            "PEYOTE",
            "BLISTA2",
            "CARBONIZZARE",
            "ELEGY",
            "FUSILADE",
            "JESTER",
            "NINEF",
            "RAPIDGT",
            "SURANO",
            "INFERNUS",
            "SULTANRS",
            "VACCA",
            "DLOADER",
            "REBEL2",
            "SANDKING",
            "BISON3",
            "BURRITO3",
            "SURFER"
        };

        public VehicleDefinition(string model, Color primaryColor, Color secondaryColor, Color pearlescentColor, string plate, string ownerName)
        {
            Model = model;
            PrimaryColor = primaryColor;
            SecondaryColor = secondaryColor;
            PearlescentColor = pearlescentColor;
            Plate = plate;
            _ownerName = ownerName;
        }

        public Vehicle Create(Vector3 postion, int heading, Ped driver = null)
        {
            if (!Settings.useStoryModeCharacters)
            {
                Vehicle randomVehicle = new Vehicle(VehicleModels[MathHelper.GetRandomInteger(VehicleModels.Count)], postion, heading)
                {
                    IsPersistent = true,
                };

                if (driver)
                    driver.WarpIntoVehicle(randomVehicle, -1);

                return randomVehicle;
            }

            Vehicle vehicle = new Vehicle(Model, postion, heading)
            {
                IsPersistent = true,
                PrimaryColor = PrimaryColor,
                SecondaryColor = SecondaryColor,
                PearlescentColor = PearlescentColor,
                LicensePlate = Plate,
            };
            if (driver)
            {
                Functions.SetVehicleOwnerName(vehicle, _ownerName ?? Functions.GetPersonaForPed(driver).FullName);
                driver.WarpIntoVehicle(vehicle, -1);
            }

            return vehicle;
        }
    }

    public static class Vehicles
    {
        public static readonly VehicleDefinition FranklinCar =
            new VehicleDefinition("BUFFALO2", Color.FromArgb(240, 240, 240), Color.FromArgb(240, 240, 240), Color.FromArgb(0, 8, 8, 8), "FC1988", "Franklin Clinton");

        public static readonly VehicleDefinition FranklinBike =
            new VehicleDefinition("BAGGER", Color.FromArgb(0, 56, 5), Color.FromArgb(8, 8, 8), Color.FromArgb(0, 42, 54, 37), "FC88", "Franklin Clinton");

        public static readonly VehicleDefinition MichaelCar =
            new VehicleDefinition("TAILGATER", Color.FromArgb(8, 8, 8), Color.FromArgb(8, 8, 8), Color.FromArgb(0, 8, 8, 8), "5MDS003", "Michael De Santa");

        public static readonly VehicleDefinition TrevorCar =
            new VehicleDefinition("BODHI2", Color.FromArgb(71, 14, 14), Color.FromArgb(8, 8, 8), Color.FromArgb(0, 8, 8, 8), "BETTY 32", "Trevor Philips");

        public static readonly VehicleDefinition AmandaCar =
            new VehicleDefinition("SENTINEL2", Color.FromArgb(255, 138, 11, 0), Color.FromArgb(255, 138, 11, 0), Color.FromArgb(0, 240, 240, 240), "KRYST4L", "Amanda De Santa");
    }
}
