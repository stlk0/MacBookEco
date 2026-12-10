using System;
using MacBookEco.AppPolicy;
using MacBookEco.Core;
using MacBookEco.Platform.Windows;

namespace MacBookEco.Tests.Core
{
    internal static class TestRunner
    {
        // Reviewed synthetic fixture. Per-unit serial and manufacture bytes are
        // cleared; the checksum is recomputed. The normalized profile signature
        // and both reviewed timings are unchanged.
        private const string ReviewedAppa044Edid =
            "00 FF FF FF FF FF FF 00 06 10 44 A0 00 00 00 00 " +
            "00 00 01 04 B5 22 16 78 02 0F B1 AE 52 43 B0 26 " +
            "0D 50 54 00 00 00 01 01 01 01 01 01 01 01 01 01 " +
            "01 01 01 01 01 01 E7 91 00 50 C0 80 37 70 08 20 " +
            "98 08 59 D7 10 00 00 1A 00 00 00 FC 00 43 6F 6C " +
            "6F 72 20 4C 43 44 0A 20 20 20 00 00 00 10 00 00 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 10 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 BC";

        // Second reviewed APPA044 base-block variant. Per-unit bytes 12-17
        // are cleared and its checksum is recomputed. The only normalized
        // difference from the first fixture is byte 26 (A1 instead of B1).
        private const string ReviewedAppa044Faf4Edid =
            "00 FF FF FF FF FF FF 00 06 10 44 A0 00 00 00 00 " +
            "00 00 01 04 B5 22 16 78 02 0F A1 AE 52 43 B0 26 " +
            "0D 50 54 00 00 00 01 01 01 01 01 01 01 01 01 01 " +
            "01 01 01 01 01 01 E7 91 00 50 C0 80 37 70 08 20 " +
            "98 08 59 D7 10 00 00 1A 00 00 00 FC 00 43 6F 6C " +
            "6F 72 20 4C 43 44 0A 20 20 20 00 00 00 10 00 00 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 10 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 CC";

        // Public APPA044 fixture for the Radeon Pro 5300M report in issue #15.
        // Per-unit serial and manufacture bytes are cleared and the checksum
        // is recomputed. The DisplayID extension is deliberately not retained.
        private const string ReviewedAppa044235fEdid =
            "00 FF FF FF FF FF FF 00 06 10 44 A0 00 00 00 00 " +
            "00 00 01 04 B5 22 16 78 02 0F 51 AE 52 43 B0 26 " +
            "0E 50 54 00 00 00 01 01 01 01 01 01 01 01 01 01 " +
            "01 01 01 01 01 01 E7 91 00 50 C0 80 37 70 08 20 " +
            "98 08 59 D7 10 00 00 1A 00 00 00 00 00 00 00 00 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 93";

        // Public APPA044 fixture for the Radeon Pro 5500M report in issue #8.
        // Per-unit serial and manufacture bytes are cleared and the checksum
        // is recomputed. The DisplayID extension is deliberately not retained.
        private const string ReviewedAppa0444b2eEdid =
            "00 FF FF FF FF FF FF 00 06 10 44 A0 00 00 00 00 " +
            "00 00 01 04 B5 22 16 78 02 0F 81 AE 52 43 B0 26 " +
            "0E 50 54 00 00 00 01 01 01 01 01 01 01 01 01 01 " +
            "01 01 01 01 01 01 E7 91 00 50 C0 80 37 70 08 20 " +
            "98 08 59 D7 10 00 00 1A 00 00 00 FC 00 43 6F 6C " +
            "6F 72 20 4C 43 44 0A 20 20 20 00 00 00 10 00 00 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 10 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 EB";

        // Public sanitized APPA044 fixture from issue #19. Its only normalized
        // difference from the primary fixture is byte 26 (91 instead of B1).
        private const string ReviewedAppa044Ae80Edid =
            "00 FF FF FF FF FF FF 00 06 10 44 A0 00 00 00 00 " +
            "00 00 01 04 B5 22 16 78 02 0F 91 AE 52 43 B0 26 " +
            "0D 50 54 00 00 00 01 01 01 01 01 01 01 01 01 01 " +
            "01 01 01 01 01 01 E7 91 00 50 C0 80 37 70 08 20 " +
            "98 08 59 D7 10 00 00 1A 00 00 00 00 00 00 00 00 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 54";

        // Public sanitized APPA044 fixture from issue #25. Its native DTD
        // carries another image size (00 E0 31 instead of 59 D7 10).
        private const string ReviewedAppa044Ebb2Edid =
            "00 FF FF FF FF FF FF 00 06 10 44 A0 00 00 00 00 " +
            "00 00 01 04 B5 22 16 78 02 0F 41 AE 52 43 B0 26 " +
            "0E 50 54 00 00 00 01 01 01 01 01 01 01 01 01 01 " +
            "01 01 01 01 01 01 E7 91 00 50 C0 80 37 70 08 20 " +
            "98 08 00 E0 31 00 00 1A 00 00 00 00 00 00 00 00 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 " +
            "00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 D2";

        private const string Exact48Dtd =
            "DC 91 00 50 C0 80 24 72 08 20 98 08 59 D7 10 00 00 1A";

        private const string ExactEco60Dtd =
            "20 92 00 50 C0 80 3C 70 08 20 98 08 59 D7 10 00 00 1A";

        private const string LegacyExact58Dtd =
            "E7 91 00 50 C0 80 80 70 08 20 98 08 59 D7 10 00 00 1A";

        internal static TestCase[] CreateCases()
        {
            return new[]
            {
                Test(
                    "Reviewed APPA044 fixture parses as exact native 60 Hz",
                    ParseOriginalEdid),
                Test("Detailed timing round-trips byte for byte", DetailedTimingRoundTrip),
                Test(
                    "Exact 48 Hz and 60 Hz Eco DTDs use both free slots",
                    InsertExactEcoModes),
                Test(
                    "Display mode registry drives every current profile",
                    DisplayModeRegistryDrivesProfiles),
                Test(
                    "Normalized signature is stable after managed insertion",
                    NormalizedSignature),
                Test(
                    "Exact journal fingerprint recovers a stale owned EDID",
                    RecoverStaleOwnedEdid),
                Test(
                    "Legacy 48 Hz upgrade preserves the factory EDID",
                    LegacyUpgradePreservesFactoryEdid),
                Test("Known hardware selects the reviewed profile", KnownProfileMatches),
                Test(
                    "Legacy 48 Hz profile remains recovery-only",
                    LegacyProfileRemainsRecoveryOnly),
                Test(
                    "Legacy 58 Hz profile remains owned for recovery",
                    Legacy58HzProfileRemainsOwned),
                Test(
                    "Alternate APPA044 EDID selects its exact profile",
                    AlternateAppa044ProfileMatches),
                Test(
                    "Reported APPA044 EDID selects its exact profile",
                    ReportedAppa044ProfileMatches),
                Test(
                    "Radeon Pro 5500M APPA044 EDID selects its exact profile",
                    Radeon5500Appa044ProfileMatches),
                Test(
                    "AE80F34E APPA044 selects its profile with a driver warning",
                    Ae80Appa044ProfileMatches),
                Test(
                    "AE80F34E APPA044 still rejects an unreviewed EDID",
                    Ae80Appa044UnknownVariantRejected),
                Test(
                    "EBB24429 APPA044 adds modes with its own image size",
                    Ebb2Appa044ProfileMatches),
                Test("Unknown hardware and unknown layout are rejected", UnknownProfileRejected),
                Test("Occupied descriptor layout refuses insertion", OccupiedLayoutRejected),
                Test("Hardware support is distinct from install readiness", CapabilitySplit),
                Test("Monitor identity and endpoint contracts stay separate", IdentityContracts),
                Test(
                    "EDID recovery policy covers every durable retry boundary",
                    RecoveryPolicyMatrix),
                Test(
                    "Protected EDID journal recognizes exact historical bytes",
                    ProtectedJournalOwnershipClassification),
                Test(
                    "EDID journal transition matrix is exhaustive",
                    EdidTransitionMatrix),
                Test(
                    "EDID recovery policy rejects unknown inputs",
                    RecoveryPolicyRejectsUnknownInputs),
                Test(
                    "Refresh-only mode selection preserves the complete current key",
                    RefreshOnlyModeSelectionPreservesCurrentKey),
                Test(
                    "Refresh-only mode selection rejects changed display properties",
                    RefreshOnlyModeSelectionRejectsChangedDisplayProperties),
                Test(
                    "CPU preset catalog exposes immutable reviewed policy",
                    PowerPresetCatalogIsImmutable),
                Test(
                    "Power recovery policy covers every durable retry boundary",
                    PowerRecoveryPolicyMatrix),
                Test(
                    "Power fault recovery retains one resource across a full cycle",
                    PowerFaultRecoveryRetainsSingleResource),
                Test(
                    "Power preset switching durably reuses the owned scheme",
                    PowerPresetSwitchReusesOwnedScheme),
                Test(
                    "Power recovery policy fails closed on unknown live facts",
                    PowerRecoveryPolicyFailsClosed),
                Test(
                    "Terminal status readers require exact live managed state",
                    TerminalStatusReadersRequireExactLiveState),
                Test(
                    "Power ownership includes every supported live setting",
                    PowerOwnershipIncludesLiveSettings),
                Test("Invalid checksum is rejected", InvalidChecksumRejected)
            };
        }

        private static TestCase Test(string name, Action body)
        {
            return new TestCase("Core: " + name, body);
        }

        private static void ParseOriginalEdid()
        {
            var edid = CreateOriginal();
            var native = edid.PreferredTiming;

            Check.Equal("APP", edid.ManufacturerCode);
            Check.Equal((ushort)0xA044, edid.ProductCode);
            Check.Equal("APPA044", edid.HardwareId);
            Check.Equal(1, (int)edid.ExtensionBlockCount);
            Check.Equal(3072, native.HorizontalActive);
            Check.Equal(1920, native.VerticalActive);
            Check.Equal(3152, native.HorizontalTotal);
            Check.Equal(1975, native.VerticalTotal);
            Check.Equal(8, native.HorizontalSyncOffset);
            Check.Equal(32, native.HorizontalSyncPulseWidth);
            Check.Equal(40, native.HorizontalBackPorch);
            Check.Equal(41, native.VerticalSyncOffset);
            Check.Equal(8, native.VerticalSyncPulseWidth);
            Check.Equal(6, native.VerticalBackPorch);
            Check.Near(373.51, native.PixelClockMegahertz, 0.001);
            Check.Near(59.999679, native.RefreshRateHertz, 0.00001);
            Check.Equal(2, edid.FindFreeDescriptor());
            Check.Equal(2, edid.CountFreeDescriptors());
            Check.True(EdidBaseBlock.HasValidChecksum(edid.ToByteArray()));
        }

        private static void DetailedTimingRoundTrip()
        {
            var nativeBytes = HexCodec.Parse(
                "E7 91 00 50 C0 80 37 70 08 20 98 08 59 D7 10 00 00 1A");
            var native = DetailedTiming.Parse(nativeBytes);
            Check.BytesEqual(nativeBytes, native.ToByteArray());

            var targetBytes = HexCodec.Parse(Exact48Dtd);
            var target = DetailedTiming.Parse(targetBytes);
            Check.BytesEqual(targetBytes, target.ToByteArray());
            Check.Equal(3152, target.HorizontalTotal);
            Check.Equal(2468, target.VerticalTotal);
            Check.Equal(499, target.VerticalBackPorch);
            Check.Near(373.40, target.PixelClockMegahertz, 0.001);
            Check.Near(48.000189, target.RefreshRateHertz, 0.00001);

            var targetEco = DetailedTiming.ParseHex(ExactEco60Dtd);
            Check.Equal(3152, targetEco.HorizontalTotal);
            Check.Equal(1980, targetEco.VerticalTotal);
            Check.Equal(11, targetEco.VerticalBackPorch);
            Check.Near(374.08, targetEco.PixelClockMegahertz, 0.001);
            Check.Near(59.939496, targetEco.RefreshRateHertz, 0.00001);
        }

        private static void InsertExactEcoModes()
        {
            var original = CreateOriginal();
            var originalBytes = original.ToByteArray();
            var target48 = DetailedTiming.ParseHex(Exact48Dtd);
            var targetEco = DetailedTiming.ParseHex(ExactEco60Dtd);
            var modified = original
                .InsertDetailedTiming(target48)
                .InsertDetailedTiming(targetEco);

            Check.BytesEqual(
                original.PreferredTiming.ToByteArray(),
                modified.PreferredTiming.ToByteArray());
            Check.BytesEqual(
                target48.ToByteArray(),
                modified.GetDetailedTiming(2).ToByteArray());
            Check.BytesEqual(
                targetEco.ToByteArray(),
                modified.GetDetailedTiming(3).ToByteArray());
            Check.True(modified.ContainsDetailedTiming(target48));
            Check.True(modified.ContainsDetailedTiming(targetEco));
            Check.Equal(0, modified.CountFreeDescriptors());
            Check.True(EdidBaseBlock.HasValidChecksum(modified.ToByteArray()));
            Check.Equal(1, (int)modified.ExtensionBlockCount);
            Check.BytesEqual(originalBytes, original.ToByteArray());

            // Insertion is deliberately idempotent for crash/retry recovery.
            Check.BytesEqual(
                modified.ToByteArray(),
                modified.InsertDetailedTiming(target48)
                    .InsertDetailedTiming(targetEco)
                    .ToByteArray());
        }

        private static void RecoverStaleOwnedEdid()
        {
            EdidBaseBlock original = CreateOriginal();
            Sha256Digest originalFingerprint = Sha256Digest.Compute(
                original.ToByteArray());
            EdidBaseBlock stale59 = original.InsertDetailedTiming(
                DetailedTiming.ParseHex(
                    "C6 94 00 50 C0 80 80 70 08 20 98 08 59 D7 10 00 00 1A"));

            EdidBaseBlock recovered;
            Check.True(stale59.TryRecoverExactOriginal(
                originalFingerprint,
                out recovered));
            Check.BytesEqual(
                original.ToByteArray(),
                recovered.ToByteArray());

            EdidBaseBlock staleEco = original
                .InsertDetailedTiming(DetailedTiming.ParseHex(Exact48Dtd))
                .InsertDetailedTiming(DetailedTiming.ParseHex(ExactEco60Dtd));
            Check.True(staleEco.TryRecoverExactOriginal(
                originalFingerprint,
                out recovered));
            Check.BytesEqual(
                original.ToByteArray(),
                recovered.ToByteArray());

            const string DeviceInstanceId =
                "MONITOR\\APPA044\\STALE-OWNED-OVERRIDE";
            ResolvedMonitorTarget target = CreateResolvedTarget(
                DeviceInstanceId,
                stale59);
            MonitorIdentity identity = MonitorIdentity.FromExactBaseEdid(
                DeviceInstanceId,
                "APPA044",
                original);
            Check.False(target.MatchesIdentity(identity));
            Check.True(target.MatchesIdentity(
                identity,
                Sha256Digest.Compute(staleEco.ToByteArray())));
            Check.True(target.TryResolveOriginalBaseEdid(
                identity,
                out recovered));
            Check.BytesEqual(
                original.ToByteArray(),
                recovered.ToByteArray());

            byte[] foreignBytes = stale59.ToByteArray();
            foreignBytes[24] ^= 0x01;
            EdidBaseBlock.UpdateChecksum(foreignBytes);
            Check.False(new EdidBaseBlock(foreignBytes)
                .TryRecoverExactOriginal(
                    originalFingerprint,
                    out recovered));
        }

        private static void LegacyUpgradePreservesFactoryEdid()
        {
            EdidBaseBlock original = CreateOriginal();
            HardwareSnapshot originalHardware = CreateKnownHardware(original);
            DisplayProfile legacy = ProfileCatalog.GetById(
                ProfileCatalog.MacBookPro161Appa044ProfileId);
            EdidBaseBlock legacyEdid = legacy.BuildOverride(originalHardware);
            HardwareSnapshot observedHardware = CreateKnownHardware(legacyEdid);

            Check.True(ProfileCatalog.Select(observedHardware).CanInstall);

            const string DeviceInstanceId =
                "MONITOR\\APPA044\\LEGACY-48-UPGRADE";
            ResolvedMonitorTarget legacyTarget = CreateResolvedTarget(
                DeviceInstanceId,
                legacyEdid);
            MonitorIdentity factoryIdentity =
                MonitorIdentity.FromExactBaseEdid(
                    DeviceInstanceId,
                    "APPA044",
                    original);
            EdidJournal previous = new EdidJournal(
                JournalOperationId.NewId(),
                new JournalGeneration(2),
                new DateTime(2026, 8, 21, 12, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 8, 21, 12, 0, 0, DateTimeKind.Utc),
                EdidJournalState.Restored,
                new EdidJournalPayload(
                    new EdidTargetIdentity(legacy.Id, factoryIdentity),
                    Sha256Digest.Compute(legacyEdid.ToByteArray())));

            Check.True(EdidRecoveryPolicy.RequiresOriginalForNewInstall(
                previous.State));
            Check.Equal(
                EdidLiveOverrideState.Absent,
                EdidRecoveryPolicy.ClassifyProtectedJournalOverride(
                    null,
                    previous.Payload.OwnedOverrideHash));
            EdidBaseBlock installEdid;
            Check.True(legacyTarget.TryResolveOriginalBaseEdid(
                previous.Payload.Target.Monitor,
                out installEdid));
            HardwareSnapshot installHardware = CreateKnownHardware(installEdid);
            Check.BytesEqual(
                original.ToByteArray(),
                installHardware.Edid.ToByteArray());

            DisplayProfile upgradedProfile =
                ProfileCatalog.Select(installHardware).Profile;
            EdidBaseBlock upgradedEdid = upgradedProfile.BuildOverride(
                installHardware);
            MonitorIdentity upgradedOriginalIdentity =
                MonitorIdentity.FromExactBaseEdid(
                    DeviceInstanceId,
                    "APPA044",
                    installHardware.Edid);
            Check.Equal(
                factoryIdentity.EdidFingerprint,
                upgradedOriginalIdentity.EdidFingerprint);
            EdidJournalPayload upgradedPayload = new EdidJournalPayload(
                new EdidTargetIdentity(
                    upgradedProfile.Id,
                    upgradedOriginalIdentity),
                Sha256Digest.Compute(upgradedEdid.ToByteArray()));
            ResolvedMonitorTarget factoryTarget = CreateResolvedTarget(
                DeviceInstanceId,
                original);
            Check.True(factoryTarget.MatchesIdentity(
                upgradedPayload.Target.Monitor,
                upgradedPayload.OwnedOverrideHash));
            Check.Equal(
                ManagedResourceState.Restored,
                EdidStatusReader.ClassifyTerminalState(
                    EdidJournalState.Restored,
                    EdidLiveOverrideState.Absent));
        }

        private static ResolvedMonitorTarget CreateResolvedTarget(
            string deviceInstanceId,
            EdidBaseBlock edid)
        {
            MonitorDeviceRecord record = new MonitorDeviceRecord();
            record.DeviceInstanceId = deviceInstanceId;
            record.HardwareId = "MONITOR\\APPA044";
            record.Edid = edid.ToByteArray();
            return ResolvedMonitorTarget.FromRecord(record, null, 0, 0);
        }

        private static void NormalizedSignature()
        {
            var original = CreateOriginal();
            var modified = original.InsertDetailedTiming(DetailedTiming.ParseHex(Exact48Dtd));

            Check.Equal(
                Sha256Digest.ParseCanonical(
                    "CDA0E18080DE8CAC744C66A5374A53CBBA1999115FA5FE2DBD949980649AF3F5"),
                original.NormalizedSignature);
            Check.Equal(original.NormalizedSignature, modified.NormalizedSignature);
            Check.Equal(
                ProfileCatalog.All[0].NormalizedEdidSignature,
                original.NormalizedSignature);
            Check.Equal(
                original.NormalizedSignature,
                Sha256Digest.ParseHex(
                    "CD:A0:E1:80:80:DE:8C:AC:74:4C:66:A5:37:4A:53:CB:"
                    + "BA:19:99:11:5F:A5:FE:2D:BD:94:99:80:64:9A:F3:F5"));

            byte[] publicFixture = original.ToPublicProfileFixture();
            Check.True(EdidBaseBlock.HasValidChecksum(publicFixture));
            Check.BytesEqual(
                original.PreferredTiming.ToByteArray(),
                new EdidBaseBlock(publicFixture).PreferredTiming.ToByteArray());
            Check.Equal(
                original.NormalizedSignature,
                new EdidBaseBlock(publicFixture).NormalizedSignature);
            for (var index = 12; index <= 17; index++)
            {
                Check.Equal((byte)0, publicFixture[index]);
            }

            for (
                var index = EdidBaseBlock.FirstDescriptorOffset
                    + DetailedTiming.EncodedLength;
                index < 126;
                index++)
            {
                Check.Equal((byte)0, publicFixture[index]);
            }

            byte[] anotherUnit = original.ToByteArray();
            anotherUnit[12] = 0x12;
            anotherUnit[13] = 0x34;
            anotherUnit[14] = 0x56;
            anotherUnit[15] = 0x78;
            anotherUnit[16] = 0x2A;
            anotherUnit[17] = 0x21;
            anotherUnit[127] = 0;
            int checksum = 0;
            for (int index = 0; index < 127; index++)
            {
                checksum = (checksum + anotherUnit[index]) & 0xFF;
            }
            anotherUnit[127] = (byte)((256 - checksum) & 0xFF);

            EdidBaseBlock samePanelAnotherUnit =
                new EdidBaseBlock(anotherUnit);
            Check.Equal(
                original.NormalizedSignature,
                samePanelAnotherUnit.NormalizedSignature);
            Check.That(
                !Sha256Digest.Compute(original.ToByteArray()).Equals(
                    Sha256Digest.Compute(anotherUnit)),
                "exact EDID fingerprints must remain unit-specific");
        }

        private static void KnownProfileMatches()
        {
            var hardware = CreateKnownHardware(CreateOriginal());
            var selected = ProfileCatalog.Select(hardware);

            Check.True(selected.HardwareSupported);
            Check.NotNull(selected.Profile);
            Check.Equal(
                ProfileCatalog.MacBookPro161Appa044EcoModesProfileId,
                selected.Profile.Id);
            Check.Equal(0, selected.ClosestMatch.RejectionReasons.Count);
            Check.Equal(0, selected.ClosestMatch.Warnings.Count);

            var installed = selected.Profile.BuildOverride(hardware);
            Check.True(installed.ContainsDetailedTiming(
                selected.Profile.GetTargetMode(48).Timing));
            Check.True(installed.ContainsDetailedTiming(
                selected.Profile.GetTargetMode(59).Timing));
            Check.False(selected.Profile.GetTargetMode(59).Experimental);
            Check.Equal(
                selected.Profile,
                ProfileCatalog.FindExactInstalledProfile(
                    hardware,
                    installed.ToByteArray(),
                    59));

            var otherDriver = new HardwareSnapshot(
                "Apple Inc.",
                "MacBookPro16,1",
                true,
                "MONITOR\\APPA044\\REDACTED",
                CreateOriginal(),
                "AMD Radeon Pro 5300M",
                "PCI\\VEN_1002&DEV_7340&SUBSYS_REDACTED",
                "99.0.0.0");
            var warningMatch = selected.Profile.Match(otherDriver);
            Check.True(warningMatch.HardwareSupported);
            Check.Equal(1, warningMatch.Warnings.Count);
        }

        private static void DisplayModeRegistryDrivesProfiles()
        {
            Check.Equal(3, ProfileCatalog.Modes.Count);
            Check.Equal(
                59,
                ProfileCatalog.EcoMode.WindowsRefreshRate);
            DisplayRefreshMode ecoProfileMode =
                ProfileCatalog.All[0].GetTargetMode(
                    ProfileCatalog.EcoMode.WindowsRefreshRate);
            Check.Equal(
                60000U,
                ecoProfileMode.ExpectedRefreshRateNumerator);
            Check.Equal(
                1001U,
                ecoProfileMode.ExpectedRefreshRateDenominator);
            Check.Equal(
                ProfileCatalog.EcoMode,
                ProfileCatalog.GetModeForWindowsSelector(59.0));
            Check.True(
                ProfileCatalog.GetModeForWindowsSelector(59.94) == null);

            for (var modeIndex = 0;
                modeIndex < ProfileCatalog.Modes.Count;
                modeIndex++)
            {
                DisplayModeDefinition definition =
                    ProfileCatalog.Modes[modeIndex];
                Check.True(
                    DisplayModeSelectionPolicy.IsWatchdogRecoveryRefreshRate(
                        definition.WindowsRefreshRate));

                for (var profileIndex = 0;
                    profileIndex < ProfileCatalog.All.Count;
                    profileIndex++)
                {
                    DisplayRefreshMode profileMode =
                        ProfileCatalog.All[profileIndex].GetTargetMode(
                            definition.WindowsRefreshRate);
                    if (definition.RequiresOwnedSupport)
                    {
                        Check.NotNull(profileMode);
                        Check.True(ReferenceEquals(
                            definition,
                            profileMode.Definition));
                    }
                    else
                    {
                        Check.True(profileMode == null);
                    }
                }
            }
        }

        private static void AlternateAppa044ProfileMatches()
        {
            EdidBaseBlock edid =
                EdidBaseBlock.ParseHex(ReviewedAppa044Faf4Edid);
            HardwareSnapshot hardware = CreateKnownHardware(edid);
            ProfileSelectionResult selected = ProfileCatalog.Select(hardware);

            Check.True(selected.HardwareSupported);
            Check.NotNull(selected.Profile);
            Check.Equal(
                ProfileCatalog.MacBookPro161Appa044Faf4EcoModesProfileId,
                selected.Profile.Id);
            Check.Equal(
                Sha256Digest.ParseCanonical(
                    "FAF4A9C16A6B394896D75DAA3280D84"
                    + "A61744EA07ED2F7CC21E6CFBCF1B4D2DF"),
                edid.NormalizedSignature);
            Check.True(
                selected.Profile.BuildOverride(hardware)
                    .ContainsDetailedTiming(
                        selected.Profile.GetTargetMode(59).Timing));
            Check.True(selected.Profile.GetTargetMode(59).Experimental);
        }

        private static void ReportedAppa044ProfileMatches()
        {
            EdidBaseBlock edid =
                EdidBaseBlock.ParseHex(ReviewedAppa044235fEdid);
            HardwareSnapshot hardware = CreateKnownHardware(edid);
            ProfileSelectionResult selected = ProfileCatalog.Select(hardware);

            Check.True(selected.HardwareSupported);
            Check.NotNull(selected.Profile);
            Check.Equal(
                ProfileCatalog.MacBookPro161Appa044235fEcoModesProfileId,
                selected.Profile.Id);
            Check.Equal(
                Sha256Digest.ParseCanonical(
                    "235FB43D444EEB6055EED98766FBA83F"
                    + "751998DA3F53068F06A2949744AB1EFF"),
                edid.NormalizedSignature);
            Check.Equal(0, selected.ClosestMatch.RejectionReasons.Count);
            Check.Equal(0, selected.ClosestMatch.Warnings.Count);
            EdidBaseBlock installed = selected.Profile.BuildOverride(hardware);
            Check.True(installed.ContainsDetailedTiming(
                selected.Profile.GetTargetMode(48).Timing));
            Check.True(installed.ContainsDetailedTiming(
                selected.Profile.GetTargetMode(59).Timing));
            Check.True(selected.Profile.GetTargetMode(59).Experimental);
        }

        private static void Ae80Appa044ProfileMatches()
        {
            EdidBaseBlock edid = EdidBaseBlock.ParseHex(ReviewedAppa044Ae80Edid);
            var hardware = new HardwareSnapshot(
                "Apple Inc.",
                "MacBookPro16,1",
                true,
                "APPA044",
                edid,
                "AMD Radeon Pro 5300M",
                "PCI\\VEN_1002&DEV_7340",
                "32.0.12019.1028");
            ProfileSelectionResult selected = ProfileCatalog.Select(hardware);

            Check.True(selected.HardwareSupported);
            Check.True(selected.CanInstall);
            Check.NotNull(selected.Profile);
            Check.Equal(
                ProfileCatalog.MacBookPro161Appa044Ae80EcoModesProfileId,
                selected.Profile.Id);
            Check.Equal(
                Sha256Digest.ParseCanonical(
                    "AE80F34E61DF49EA7A6FFD30520C2B1C9"
                    + "C68C3CCF8FC629C2A4A0DAE36A28E7C"),
                edid.NormalizedSignature);
            Check.Equal(0, selected.ClosestMatch.RejectionReasons.Count);
            Check.Equal(1, selected.ClosestMatch.Warnings.Count);
            Check.Equal("30.0.13045.22003", selected.Profile.VerifiedDriverVersion);

            EdidBaseBlock installed = selected.Profile.BuildOverride(hardware);
            Check.True(EdidBaseBlock.HasValidChecksum(installed.ToByteArray()));
            Check.Equal(edid.NormalizedSignature, installed.NormalizedSignature);
            Check.BytesEqual(
                edid.PreferredTiming.ToByteArray(),
                installed.PreferredTiming.ToByteArray());
            Check.True(installed.ContainsDetailedTiming(
                DetailedTiming.ParseHex(Exact48Dtd)));
            Check.True(installed.ContainsDetailedTiming(
                DetailedTiming.ParseHex(ExactEco60Dtd)));
            Check.True(selected.Profile.GetTargetMode(59).Experimental);
            Check.Equal(
                selected.Profile,
                ProfileCatalog.FindExactInstalledProfile(
                    hardware,
                    installed.ToByteArray(),
                    59));
        }

        private static void Ae80Appa044UnknownVariantRejected()
        {
            byte[] bytes = EdidBaseBlock.ParseHex(
                ReviewedAppa044Ae80Edid).ToByteArray();
            bytes[26] = 0x92;
            EdidBaseBlock.UpdateChecksum(bytes);
            HardwareSnapshot hardware = CreateKnownHardware(new EdidBaseBlock(bytes));

            Check.False(ProfileCatalog.Select(hardware).HardwareSupported);
            DisplayProfile profile = ProfileCatalog.GetById(
                ProfileCatalog.MacBookPro161Appa044Ae80EcoModesProfileId);
            Check.False(profile.Match(hardware).CanInstall);
            Check.Throws<InvalidOperationException>(
                delegate { profile.BuildOverride(hardware); });
        }

        private static void Ebb2Appa044ProfileMatches()
        {
            EdidBaseBlock edid = EdidBaseBlock.ParseHex(ReviewedAppa044Ebb2Edid);
            var hardware = new HardwareSnapshot(
                "Apple Inc.",
                "MacBookPro16,1",
                true,
                "APPA044",
                edid,
                "AMD Radeon Pro 5500M",
                "PCI\\VEN_1002&DEV_7340",
                "30.0.13045.22003");
            ProfileSelectionResult selected = ProfileCatalog.Select(hardware);

            Check.True(selected.CanInstall);
            Check.Equal(
                ProfileCatalog.MacBookPro161Appa044Ebb2EcoModesProfileId,
                selected.Profile.Id);
            Check.Equal(0, selected.ClosestMatch.Warnings.Count);
            Check.True(selected.Profile.GetTargetMode(59).Experimental);

            EdidBaseBlock installed = selected.Profile.BuildOverride(hardware);
            Check.BytesEqual(
                edid.PreferredTiming.ToByteArray(),
                installed.PreferredTiming.ToByteArray());
            Check.True(installed.ContainsDetailedTiming(DetailedTiming.ParseHex(
                "DC 91 00 50 C0 80 24 72 08 20 98 08 00 E0 31 00 00 1A")));
            Check.True(installed.ContainsDetailedTiming(DetailedTiming.ParseHex(
                "20 92 00 50 C0 80 3C 70 08 20 98 08 00 E0 31 00 00 1A")));
            Check.False(installed.ContainsDetailedTiming(
                DetailedTiming.ParseHex(Exact48Dtd)));
            Check.Equal(
                selected.Profile,
                ProfileCatalog.FindExactInstalledProfile(
                    hardware,
                    installed.ToByteArray(),
                    59));
        }

        private static void LegacyProfileRemainsRecoveryOnly()
        {
            HardwareSnapshot hardware = CreateKnownHardware(CreateOriginal());
            DisplayProfile legacy = ProfileCatalog.GetById(
                ProfileCatalog.MacBookPro161Appa044ProfileId);

            Check.NotNull(legacy);
            Check.NotNull(legacy.GetTargetMode(48));
            Check.True(legacy.GetTargetMode(58) == null);
            Check.Equal(
                ProfileCatalog.MacBookPro161Appa044EcoModesProfileId,
                ProfileCatalog.Select(hardware).Profile.Id);
            Check.Equal(
                1,
                legacy.BuildOverride(hardware).CountFreeDescriptors());
            byte[] legacyOverride = legacy.BuildOverride(hardware).ToByteArray();
            Check.Equal(
                legacy,
                ProfileCatalog.FindExactInstalledProfile(
                    hardware,
                    legacyOverride,
                    48));
            Check.True(ProfileCatalog.FindExactInstalledProfile(
                hardware,
                legacyOverride,
                58) == null);
        }

        private static void Legacy58HzProfileRemainsOwned()
        {
            HardwareSnapshot hardware = CreateKnownHardware(CreateOriginal());
            DisplayProfile legacy = ProfileCatalog.GetById(
                "macbookpro16-1-appa044-48-58hz-v2");

            Check.NotNull(legacy);
            Check.NotNull(legacy.GetTargetMode(58));
            Check.True(legacy.GetTargetMode(59) == null);
            byte[] legacyOverride = legacy.BuildOverride(hardware).ToByteArray();
            Check.Equal(
                legacy,
                ProfileCatalog.FindExactInstalledProfile(
                    hardware,
                    legacyOverride,
                    58));
            Check.BytesEqual(
                DetailedTiming.ParseHex(LegacyExact58Dtd).ToByteArray(),
                legacy.GetTargetMode(58).Timing.ToByteArray());
        }

        private static void Radeon5500Appa044ProfileMatches()
        {
            EdidBaseBlock edid =
                EdidBaseBlock.ParseHex(ReviewedAppa0444b2eEdid);
            HardwareSnapshot hardware = new HardwareSnapshot(
                "Apple Inc.",
                "MacBookPro16,1",
                true,
                "MONITOR\\APPA044\\REDACTED",
                edid,
                "AMD Radeon Pro 5500M",
                "PCI\\VEN_1002&DEV_7340&SUBSYS_REDACTED",
                "26.20.13003.5002");
            ProfileSelectionResult selected = ProfileCatalog.Select(hardware);

            Check.True(selected.HardwareSupported);
            Check.NotNull(selected.Profile);
            Check.Equal(
                ProfileCatalog.MacBookPro161Appa0444b2eEcoModesProfileId,
                selected.Profile.Id);
            Check.Equal(
                Sha256Digest.ParseCanonical(
                    "4B2EA0633F9C80C074E8F06E891B5F17"
                    + "9444E0A417CD60AFBD190C732840B7EC"),
                edid.NormalizedSignature);
            Check.Equal(0, selected.ClosestMatch.RejectionReasons.Count);
            Check.Equal(0, selected.ClosestMatch.Warnings.Count);
            Check.True(
                selected.Profile.BuildOverride(hardware)
                    .ContainsDetailedTiming(
                        selected.Profile.GetTargetMode(59).Timing));
            Check.True(selected.Profile.GetTargetMode(59).Experimental);
        }

        private static void UnknownProfileRejected()
        {
            var wrongModel = new HardwareSnapshot(
                "Apple Inc.",
                "MacBookPro16,2",
                true,
                "APPA044",
                CreateOriginal(),
                "AMD Radeon Pro 5300M",
                "PCI\\VEN_1002&DEV_7340",
                "30.0.13045.22003");
            Check.False(ProfileCatalog.Select(wrongModel).HardwareSupported);

            var almostApple = new HardwareSnapshot(
                "Apple Computer, Inc.",
                "MacBookPro16,1",
                true,
                "APPA044",
                CreateOriginal(),
                "AMD Radeon Pro 5300M",
                "PCI\\VEN_1002&DEV_7340",
                "30.0.13045.22003");
            Check.False(ProfileCatalog.Select(almostApple).HardwareSupported);

            var unknownLayoutBytes = CreateOriginal().ToByteArray();
            unknownLayoutBytes[24] ^= 0x01;
            EdidBaseBlock.UpdateChecksum(unknownLayoutBytes);
            var unknownLayout = CreateKnownHardware(new EdidBaseBlock(unknownLayoutBytes));
            var selection = ProfileCatalog.Select(unknownLayout);
            Check.False(selection.HardwareSupported);
            Check.True(selection.ClosestMatch.RejectionReasons.Count > 0);

            var external = new HardwareSnapshot(
                "Apple Inc.",
                "MacBookPro16,1",
                false,
                "APPA044",
                CreateOriginal(),
                "AMD Radeon Pro 5300M",
                "PCI\\VEN_1002&DEV_7340",
                "30.0.13045.22003");
            Check.False(ProfileCatalog.Select(external).HardwareSupported);

            var otherGpu = new HardwareSnapshot(
                "Apple Inc.",
                "MacBookPro16,1",
                true,
                "APPA044",
                CreateOriginal(),
                "AMD Radeon Pro 5500M",
                "PCI\\VEN_1002&DEV_7341",
                "30.0.13045.22003");
            Check.False(ProfileCatalog.Select(otherGpu).HardwareSupported);
        }

        private static void OccupiedLayoutRejected()
        {
            var occupiedBytes = CreateOriginal().ToByteArray();
            SetOccupiedMonitorDescriptor(occupiedBytes, 2, 0xFC);
            SetOccupiedMonitorDescriptor(occupiedBytes, 3, 0xFD);
            EdidBaseBlock.UpdateChecksum(occupiedBytes);

            var occupied = new EdidBaseBlock(occupiedBytes);
            Check.Equal(-1, occupied.FindFreeDescriptor());
            Check.Throws<InvalidOperationException>(
                delegate
                {
                    occupied.InsertDetailedTiming(DetailedTiming.ParseHex(Exact48Dtd));
                });
        }

        private static void CapabilitySplit()
        {
            var oneSlotBytes = CreateOriginal().ToByteArray();
            SetOccupiedMonitorDescriptor(oneSlotBytes, 3, 0xFD);
            EdidBaseBlock.UpdateChecksum(oneSlotBytes);
            HardwareSnapshot oneSlotHardware = CreateKnownHardware(
                new EdidBaseBlock(oneSlotBytes));
            ProfileSelectionResult currentSelection = ProfileCatalog.Select(
                oneSlotHardware);
            Check.True(currentSelection.HardwareSupported);
            Check.False(currentSelection.CanInstall);
            Check.True(ProfileCatalog.GetById(
                    ProfileCatalog.MacBookPro161Appa044ProfileId)
                .Match(oneSlotHardware).CanInstall);

            var occupiedBytes = CreateOriginal().ToByteArray();
            SetOccupiedMonitorDescriptor(occupiedBytes, 2, 0xFC);
            SetOccupiedMonitorDescriptor(occupiedBytes, 3, 0xFD);
            EdidBaseBlock.UpdateChecksum(occupiedBytes);

            var occupiedHardware = CreateKnownHardware(
                new EdidBaseBlock(occupiedBytes));
            var selection = ProfileCatalog.Select(occupiedHardware);
            var match = selection.Profile.Match(occupiedHardware);

            Check.True(match.HardwareSupported);
            Check.False(match.CanInstall);
            Check.Equal(1, match.InstallBlockers.Count);
            Check.True(selection.HardwareSupported);
            Check.False(selection.CanInstall);
            Check.Throws<InvalidOperationException>(
                delegate
                {
                    selection.Profile.BuildOverride(occupiedHardware);
                });
        }

        private static void IdentityContracts()
        {
            var original = CreateOriginal();
            var identity = MonitorIdentity.FromNormalizedEdid(
                "display\\appa044\\4&abcd1234&0&uid00000000",
                "monitor\\appa044\\example-instance",
                original);
            var equivalent = new MonitorIdentity(
                "DISPLAY\\APPA044\\4&ABCD1234&0&UID00000000",
                "APPA044",
                "APP",
                original.NormalizedSignature);

            Check.Equal(
                "DISPLAY\\APPA044\\4&ABCD1234&0&UID00000000",
                identity.MonitorInstanceId);
            Check.Equal("APPA044", identity.PanelHardwareId);
            Check.Equal("APP", identity.ManufacturerCode);
            Check.True(identity.Equals(equivalent));

            var target = new EdidTargetIdentity(
                "macbookpro16-1-appa044-48hz",
                "DISPLAY\\APPA044\\4&ABCD1234&0&UID00000000",
                "APPA044",
                "APP",
                Sha256Digest.Compute(original.ToByteArray()));
            Check.Equal(identity.MonitorInstanceId, target.Monitor.MonitorInstanceId);
            Check.Equal(target.NormalizedEdidHash, target.Monitor.EdidFingerprint);
            Check.Throws<ArgumentException>(
                delegate
                {
                    new MonitorIdentity(
                        "HKLM\\SYSTEM\\CurrentControlSet",
                        "APPA044",
                        "APP",
                        original.NormalizedSignature);
                });

            var endpoint = new DisplayEndpoint(
                0x0102030405060708UL,
                3,
                7,
                @"\\.\display1");
            var equivalentEndpoint = new DisplayEndpoint(
                0x0102030405060708UL,
                3,
                7,
                @"\\.\DISPLAY1");

            Check.Equal(@"\\.\DISPLAY1", endpoint.GdiDeviceName);
            Check.True(endpoint.Equals(equivalentEndpoint));
            Check.Throws<ArgumentException>(
                delegate
                {
                    new DisplayEndpoint(0, 0, 0, @"\\.\DISPLAY1\\registry");
                });
        }

        private static void RecoveryPolicyMatrix()
        {
            EdidJournalState[] states =
            {
                EdidJournalState.NotInstalled,
                EdidJournalState.InstallPending,
                EdidJournalState.Installed,
                EdidJournalState.RestorePending,
                EdidJournalState.Restored,
                EdidJournalState.Conflict
            };
            EdidLiveOverrideState[] liveStates =
            {
                EdidLiveOverrideState.Absent,
                EdidLiveOverrideState.ExactOwned,
                EdidLiveOverrideState.ForeignOrInvalid
            };
            const EdidReconciliationAction StartNew =
                EdidReconciliationAction.StartNewInstall;
            const EdidReconciliationAction Write =
                EdidReconciliationAction.WriteOwnedOverride;
            const EdidReconciliationAction MarkInstalled =
                EdidReconciliationAction.MarkInstalled;
            const EdidReconciliationAction ConfirmInstalled =
                EdidReconciliationAction.ConfirmInstalled;
            const EdidReconciliationAction ReconcileRestore =
                EdidReconciliationAction.ReconcileRestoreFirst;
            const EdidReconciliationAction StartRestore =
                EdidReconciliationAction.StartRestore;
            const EdidReconciliationAction Delete =
                EdidReconciliationAction.DeleteOwnedOverride;
            const EdidReconciliationAction MarkRestored =
                EdidReconciliationAction.MarkRestored;
            const EdidReconciliationAction ConfirmRestored =
                EdidReconciliationAction.ConfirmRestored;
            const EdidReconciliationAction Conflict =
                EdidReconciliationAction.Conflict;
            const EdidReconciliationAction Blocked =
                EdidReconciliationAction.Blocked;
            EdidReconciliationAction[,] installExpected =
            {
                { StartNew, StartNew, StartNew },
                { Write, MarkInstalled, Conflict },
                { Conflict, ConfirmInstalled, Conflict },
                { ReconcileRestore, ReconcileRestore, ReconcileRestore },
                { StartNew, StartNew, StartNew },
                { Blocked, MarkInstalled, Blocked }
            };
            EdidReconciliationAction[,] restoreExpected =
            {
                { Blocked, Blocked, Blocked },
                { StartRestore, StartRestore, Conflict },
                { Conflict, StartRestore, Conflict },
                { MarkRestored, Delete, Conflict },
                { ConfirmRestored, Conflict, Conflict },
                { Blocked, Blocked, Blocked }
            };

            for (int stateIndex = 0; stateIndex < states.Length; stateIndex++)
            {
                for (int liveIndex = 0; liveIndex < liveStates.Length; liveIndex++)
                {
                    AssertEdidPolicyAction(
                        "install",
                        states[stateIndex],
                        liveStates[liveIndex],
                        installExpected[stateIndex, liveIndex],
                        EdidRecoveryPolicy.ForInstall(
                            states[stateIndex],
                            liveStates[liveIndex]));
                    AssertEdidPolicyAction(
                        "restore",
                        states[stateIndex],
                        liveStates[liveIndex],
                        restoreExpected[stateIndex, liveIndex],
                        EdidRecoveryPolicy.ForRestore(
                            states[stateIndex],
                            liveStates[liveIndex]));
                }
            }
        }

        private static void EdidTransitionMatrix()
        {
            EdidJournalState[] states =
            {
                EdidJournalState.NotInstalled,
                EdidJournalState.InstallPending,
                EdidJournalState.Installed,
                EdidJournalState.RestorePending,
                EdidJournalState.Restored,
                EdidJournalState.Conflict
            };
            bool[,] expected =
            {
                { false, true, false, false, false, false },
                { false, true, true, true, false, true },
                { false, false, true, true, false, true },
                { false, false, false, true, true, true },
                { false, false, false, false, true, false },
                { false, false, true, false, false, true }
            };

            for (int currentIndex = 0; currentIndex < states.Length; currentIndex++)
            {
                for (int nextIndex = 0; nextIndex < states.Length; nextIndex++)
                {
                    Check.That(
                        EdidJournal.CanTransition(
                            states[currentIndex],
                            states[nextIndex]) == expected[currentIndex, nextIndex],
                        string.Format(
                            "Unexpected EDID transition result for {0} -> {1}.",
                            states[currentIndex],
                            states[nextIndex]));

                    bool expectedNewOperation =
                        (states[currentIndex] == EdidJournalState.NotInstalled ||
                         states[currentIndex] == EdidJournalState.Restored) &&
                        states[nextIndex] == EdidJournalState.InstallPending;
                    Check.That(
                        EdidJournal.CanStartNewOperation(
                            states[currentIndex],
                            states[nextIndex]) == expectedNewOperation,
                        string.Format(
                            "Unexpected EDID new-operation result for {0} -> {1}.",
                            states[currentIndex],
                            states[nextIndex]));
                }
            }
        }

        private static void ProtectedJournalOwnershipClassification()
        {
            byte[] ownedOverride = new byte[EdidBaseBlock.Length];
            for (var index = 0; index < ownedOverride.Length; index++)
            {
                ownedOverride[index] = (byte)index;
            }

            Sha256Digest ownedHash = Sha256Digest.Compute(ownedOverride);
            Check.Equal(
                EdidLiveOverrideState.ExactOwned,
                EdidRecoveryPolicy.ClassifyProtectedJournalOverride(
                    ownedOverride,
                    ownedHash));
            Check.Equal(
                EdidLiveOverrideState.Absent,
                EdidRecoveryPolicy.ClassifyProtectedJournalOverride(
                    null,
                    ownedHash));

            byte[] modifiedOverride = (byte[])ownedOverride.Clone();
            modifiedOverride[64] ^= 1;
            Check.Equal(
                EdidLiveOverrideState.ForeignOrInvalid,
                EdidRecoveryPolicy.ClassifyProtectedJournalOverride(
                    modifiedOverride,
                    ownedHash));
            Check.Equal(
                EdidLiveOverrideState.ForeignOrInvalid,
                EdidRecoveryPolicy.ClassifyProtectedJournalOverride(
                    new byte[EdidBaseBlock.Length - 1],
                    ownedHash));
            Check.Throws<ArgumentNullException>(
                delegate
                {
                    EdidRecoveryPolicy.ClassifyProtectedJournalOverride(
                        ownedOverride,
                        null);
                });
        }

        private static void RecoveryPolicyRejectsUnknownInputs()
        {
            Check.Throws<ArgumentOutOfRangeException>(
                delegate
                {
                    EdidRecoveryPolicy.ForInstall(
                        (EdidJournalState)255,
                        EdidLiveOverrideState.Absent);
                });
            Check.Throws<ArgumentOutOfRangeException>(
                delegate
                {
                    EdidRecoveryPolicy.ForRestore(
                        EdidJournalState.RestorePending,
                        (EdidLiveOverrideState)255);
                });
        }

        private static void AssertEdidPolicyAction(
            string operation,
            EdidJournalState state,
            EdidLiveOverrideState liveState,
            EdidReconciliationAction expected,
            EdidReconciliationAction actual)
        {
            Check.That(
                expected == actual,
                string.Format(
                    "EDID {0} policy for {1}/{2}: expected {3}, received {4}.",
                    operation,
                    state,
                    liveState,
                    expected,
                    actual));
        }

        private static void RefreshOnlyModeSelectionPreservesCurrentKey()
        {
            Check.True(DisplayModeSelectionPolicy.IsReviewedRefreshRate(48));
            Check.True(DisplayModeSelectionPolicy.IsReviewedRefreshRate(59));
            Check.True(DisplayModeSelectionPolicy.IsReviewedRefreshRate(60));
            Check.False(DisplayModeSelectionPolicy.IsReviewedRefreshRate(58));
            Check.True(
                DisplayModeSelectionPolicy.IsWatchdogRecoveryRefreshRate(59));
            Check.True(
                DisplayModeSelectionPolicy.IsWatchdogRecoveryRefreshRate(58));
            Check.True(
                DisplayModeSelectionPolicy.IsWatchdogRecoveryRefreshRate(61));

            var current = new DisplayModeKey(
                3072,
                1920,
                24,
                60,
                0,
                0,
                0);
            var exact48 = new DisplayModeKey(
                3072,
                1920,
                24,
                48,
                0,
                0,
                0);

            Check.True(
                DisplayModeSelectionPolicy.IsExactRefreshOnlyCandidate(
                    current,
                    exact48,
                    48));
            Check.False(
                DisplayModeSelectionPolicy.IsExactRefreshOnlyCandidate(
                    current,
                    exact48,
                    60));

            var exactNativeRate = current.WithRefreshRateRational(
                120000,
                2002);
            var canonicalNativeRate = new DisplayModeKey(
                3072,
                1920,
                24,
                60,
                0,
                0,
                0,
                60000,
                1001);
            Check.Equal((uint)60000, exactNativeRate.RefreshRateNumerator);
            Check.Equal((uint)1001, exactNativeRate.RefreshRateDenominator);
            Check.True(exactNativeRate.Equals(canonicalNativeRate));
            Check.Equal(
                exactNativeRate.GetHashCode(),
                canonicalNativeRate.GetHashCode());

            Check.False(
                DisplayModeSelectionPolicy.IsExactRefreshOnlyCandidate(
                    current,
                    null,
                    48));
            Check.Throws<ArgumentNullException>(
                delegate
                {
                    DisplayModeSelectionPolicy.IsExactRefreshOnlyCandidate(
                        null,
                        exact48,
                        48);
                });
            Check.Throws<ArgumentOutOfRangeException>(
                delegate
                {
                    new DisplayModeKey(3072, 1920, 24, 60, 0, 0, 0, 0, 1);
                });
            Check.Throws<ArgumentOutOfRangeException>(
                delegate
                {
                    new DisplayModeKey(3072, 1920, 24, 60, 0, 0, 0, 1, 0);
                });
        }

        private static void RefreshOnlyModeSelectionRejectsChangedDisplayProperties()
        {
            var current = new DisplayModeKey(
                3072,
                1920,
                24,
                60,
                0,
                0,
                0);

            Check.False(
                DisplayModeSelectionPolicy.IsExactRefreshOnlyCandidate(
                    current,
                    new DisplayModeKey(3072, 1920, 32, 48, 0, 0, 0),
                    48));
            Check.False(
                DisplayModeSelectionPolicy.IsExactRefreshOnlyCandidate(
                    current,
                    new DisplayModeKey(2880, 1920, 24, 48, 0, 0, 0),
                    48));
            Check.False(
                DisplayModeSelectionPolicy.IsExactRefreshOnlyCandidate(
                    current,
                    new DisplayModeKey(3072, 1824, 24, 48, 0, 0, 0),
                    48));
            Check.False(
                DisplayModeSelectionPolicy.IsExactRefreshOnlyCandidate(
                    current,
                    new DisplayModeKey(3072, 1920, 24, 48, 1, 0, 0),
                    48));
            Check.False(
                DisplayModeSelectionPolicy.IsExactRefreshOnlyCandidate(
                    current,
                    new DisplayModeKey(3072, 1920, 24, 48, 0, 1, 0),
                    48));

            // DM_INTERLACED lives in dmDisplayFlags.  It is not a preferred
            // variant of the same 48 Hz mode; it is a different mode.
            Check.False(
                DisplayModeSelectionPolicy.IsExactRefreshOnlyCandidate(
                    current,
                    new DisplayModeKey(3072, 1920, 24, 48, 0, 0, 0x2),
                    48));

            // A persisted full target key cannot smuggle a colour-depth
            // change into the refresh-only overload either.
            Check.False(
                DisplayModeSelectionPolicy.IsExactRefreshOnlyCandidate(
                    current,
                    new DisplayModeKey(3072, 1920, 24, 48, 0, 0, 0),
                    new DisplayModeKey(3072, 1920, 32, 48, 0, 0, 0)));
        }

        private static void PowerPresetCatalogIsImmutable()
        {
            PowerPresetDefinition normal =
                PowerPresetCatalog.Get(PowerPreset.Normal);

            Check.Equal(3, PowerPresetCatalog.All.Count);
            Check.Equal(PowerPreset.Normal, normal.Preset);
            Check.Equal("Everyday", normal.DisplayName);
            Check.Equal((uint)5, normal.MinimumProcessorAc);
            Check.Equal((uint)90, normal.MaximumProcessorDc);
            Check.Equal(
                ProcessorPerformanceBoostMode.Enabled,
                normal.BoostModeAc);
            Check.Throws<NotSupportedException>(
                delegate
                {
                    PowerPresetCatalog.All.Add(normal);
                });
            Check.Throws<ArgumentOutOfRangeException>(
                delegate
                {
                    PowerPresetCatalog.Get((PowerPreset)255);
                });
        }

        private static void PowerRecoveryPolicyMatrix()
        {
            PowerOwnedSchemeState[] ownedStates =
            {
                PowerOwnedSchemeState.Missing,
                PowerOwnedSchemeState.ExactOwned,
                PowerOwnedSchemeState.UnmarkedDuplicate,
                PowerOwnedSchemeState.ForeignOrDiverged
            };
            PowerActiveSchemeRelation[] activeRelations =
            {
                PowerActiveSchemeRelation.Owned,
                PowerActiveSchemeRelation.Original,
                PowerActiveSchemeRelation.External
            };
            PowerReconciliationAction[] appliedWhenOwned =
            {
                PowerReconciliationAction.ConfirmApplied,
                PowerReconciliationAction.RetainOriginalSelection,
                PowerReconciliationAction.RetainExternalSelection
            };
            PowerReconciliationAction[] restoreWhenOwned =
            {
                PowerReconciliationAction.ActivateOriginal,
                PowerReconciliationAction.CompleteRetainedOriginal,
                PowerReconciliationAction.RetainExternalSelection
            };

            for (int ownedIndex = 0; ownedIndex < ownedStates.Length; ownedIndex++)
            {
                PowerOwnedSchemeState owned = ownedStates[ownedIndex];
                for (int existsIndex = 0; existsIndex < 2; existsIndex++)
                {
                    bool originalExists = existsIndex == 1;
                    PowerReconciliationAction creatingExpected =
                        !originalExists ||
                        owned == PowerOwnedSchemeState.ForeignOrDiverged
                            ? PowerReconciliationAction.Conflict
                            : owned == PowerOwnedSchemeState.Missing
                                ? PowerReconciliationAction.DuplicateWithRecordedGuid
                                : PowerReconciliationAction.ConfigureAndActivate;
                    AssertPowerPolicyAction(
                        "creating",
                        owned,
                        originalExists,
                        null,
                        creatingExpected,
                        PowerRecoveryPolicy.ForCreating(owned, originalExists));

                    for (int activeIndex = 0;
                        activeIndex < activeRelations.Length;
                        activeIndex++)
                    {
                        PowerActiveSchemeRelation active =
                            activeRelations[activeIndex];
                        bool canUseOwned = originalExists &&
                            owned == PowerOwnedSchemeState.ExactOwned;
                        AssertPowerPolicyAction(
                            "applied",
                            owned,
                            originalExists,
                            active,
                            canUseOwned
                                ? appliedWhenOwned[activeIndex]
                                : PowerReconciliationAction.Conflict,
                            PowerRecoveryPolicy.ForApplied(
                                owned,
                                originalExists,
                                active));
                        AssertPowerPolicyAction(
                            "restore-pending",
                            owned,
                            originalExists,
                            active,
                            canUseOwned
                                ? restoreWhenOwned[activeIndex]
                                : PowerReconciliationAction.Conflict,
                            PowerRecoveryPolicy.ForRestorePending(
                                owned,
                                originalExists,
                                active));
                    }
                }

                for (int activeIsOwnedIndex = 0;
                    activeIsOwnedIndex < 2;
                    activeIsOwnedIndex++)
                {
                    bool activeIsOwned = activeIsOwnedIndex == 1;
                    PowerReconciliationAction expected =
                        owned != PowerOwnedSchemeState.ExactOwned
                            ? PowerReconciliationAction.Conflict
                            : activeIsOwned
                                ? PowerReconciliationAction.ConfigureAndActivate
                                : PowerReconciliationAction.ReactivateRetained;
                    AssertPowerPolicyAction(
                        "inactive-retained",
                        owned,
                        true,
                        activeIsOwned
                            ? PowerActiveSchemeRelation.Owned
                            : PowerActiveSchemeRelation.External,
                        expected,
                        PowerRecoveryPolicy.ForInactiveRetained(
                            owned,
                            activeIsOwned));
                }
            }
        }

        private static void AssertPowerPolicyAction(
            string operation,
            PowerOwnedSchemeState owned,
            bool originalExists,
            PowerActiveSchemeRelation? active,
            PowerReconciliationAction expected,
            PowerReconciliationAction actual)
        {
            Check.That(
                expected == actual,
                string.Format(
                    "Power {0} policy for {1}/original={2}/active={3}: " +
                        "expected {4}, received {5}.",
                    operation,
                    owned,
                    originalExists,
                    active.HasValue ? active.Value.ToString() : "n/a",
                    expected,
                    actual));
        }

        private static void PowerFaultRecoveryRetainsSingleResource()
        {
            // This is a host-safe model of every durable boundary in a full
            // apply -> restore -> apply cycle.  It uses the production journal
            // value objects and reconciliation policy only; it does not call a
            // live power API or mutate a Windows power scheme.
            DateTime started = new DateTime(
                2026,
                7,
                30,
                12,
                0,
                0,
                DateTimeKind.Utc);
            Guid original = Guid.Parse("EA93F2E7-B985-4F7D-A3D1-1EA337B11CD1");
            Guid owned = Guid.Parse("0F555C01-3A9B-4912-8A90-6EBA504D9A10");
            Guid external = Guid.Parse("447D3A4E-E5B5-4A55-BDB9-A67FC16FD31C");
            Sha256Digest policyHash = Sha256Digest.Compute(new byte[]
            {
                0x50, 0x57, 0x52, 0x2D, 0x54, 0x45, 0x53, 0x54
            });
            PowerTargetIdentity target = new PowerTargetIdentity(
                original,
                owned,
                PowerPresetId.Cool,
                policyHash);
            PowerJournal creating = new PowerJournal(
                new JournalOperationId(Guid.Parse(
                    "7820070D-73A8-42FA-AE3F-5B840B5D9B9C")),
                new JournalGeneration(1),
                started,
                started,
                PowerJournalState.Creating,
                new PowerJournalPayload(target, PowerInactiveReason.None));

            // Durable Creating is the recoverable intent that must exist
            // before duplicate.  A crash directly after duplicate reloads the
            // exact GUID and resumes configuration instead of allocating one.
            PowerJournal afterDuplicateFault = JournalCodec.Parse(
                JournalCodec.Serialize(creating)) as PowerJournal;
            Check.NotNull(afterDuplicateFault);
            Check.Equal(PowerJournalState.Creating, afterDuplicateFault.State);
            Check.Equal((ulong)1, afterDuplicateFault.Generation.Value);
            Check.Equal(original, afterDuplicateFault.Payload.Target.OriginalSchemeId);
            Check.Equal(owned, afterDuplicateFault.Payload.Target.OwnedSchemeId);
            Check.Equal(
                PowerReconciliationAction.DuplicateWithRecordedGuid,
                PowerRecoveryPolicy.ForCreating(
                    PowerOwnedSchemeState.Missing,
                    true));
            Check.Equal(
                PowerReconciliationAction.ConfigureAndActivate,
                PowerRecoveryPolicy.ForCreating(
                    PowerOwnedSchemeState.UnmarkedDuplicate,
                    true));
            Check.Equal(
                PowerReconciliationAction.Conflict,
                PowerRecoveryPolicy.ForCreating(
                    PowerOwnedSchemeState.ForeignOrDiverged,
                    true));

            PowerJournal applied = afterDuplicateFault.TransitionTo(
                PowerJournalState.Applied,
                new PowerJournalPayload(
                    afterDuplicateFault.Payload.Target,
                    PowerInactiveReason.None),
                afterDuplicateFault.Generation.Next(),
                started.AddMinutes(1));
            Check.Equal((ulong)2, applied.Generation.Value);
            Check.Equal(
                PowerReconciliationAction.RetainOriginalSelection,
                PowerRecoveryPolicy.ForApplied(
                    PowerOwnedSchemeState.ExactOwned,
                    true,
                    PowerActiveSchemeRelation.Original));
            Check.Equal(
                PowerReconciliationAction.RetainExternalSelection,
                PowerRecoveryPolicy.ForApplied(
                    PowerOwnedSchemeState.ExactOwned,
                    true,
                    PowerActiveSchemeRelation.External));

            // An external selection leaves the owned GUID intact.  The next
            // Apply records that exact active scheme as the new return target,
            // but it cannot repurpose another owned GUID or settings policy.
            PowerJournal retained = applied.TransitionTo(
                PowerJournalState.InactiveRetained,
                new PowerJournalPayload(
                    applied.Payload.Target,
                    PowerInactiveReason.ExternalSelection),
                applied.Generation.Next(),
                started.AddMinutes(2));
            PowerTargetIdentity reactivationTarget =
                retained.Payload.Target.WithOriginalScheme(external);
            PowerJournal reactivationIntent = retained.TransitionTo(
                PowerJournalState.Creating,
                new PowerJournalPayload(
                    reactivationTarget,
                    PowerInactiveReason.None),
                retained.Generation.Next(),
                started.AddMinutes(3));
            Check.Equal((ulong)4, reactivationIntent.Generation.Value);
            Check.Equal(external, reactivationIntent.Payload.Target.OriginalSchemeId);
            Check.Equal(owned, reactivationIntent.Payload.Target.OwnedSchemeId);
            Check.True(reactivationIntent.Payload.Target.HasSameOwnedResource(
                retained.Payload.Target));
            Check.Equal(
                PowerReconciliationAction.ReactivateRetained,
                PowerRecoveryPolicy.ForInactiveRetained(
                    PowerOwnedSchemeState.ExactOwned,
                    false));

            PowerTargetIdentity replacementOwnedResource =
                new PowerTargetIdentity(
                    external,
                    Guid.Parse("1D2B4E6B-088B-42D1-8296-277E59932E88"),
                    PowerPresetId.Cool,
                    policyHash);
            Check.Throws<ArgumentException>(
                delegate
                {
                    retained.TransitionTo(
                        PowerJournalState.Creating,
                        new PowerJournalPayload(
                            replacementOwnedResource,
                            PowerInactiveReason.None),
                        retained.Generation.Next(),
                        started.AddMinutes(3));
                });

            PowerJournal reapplied = reactivationIntent.TransitionTo(
                PowerJournalState.Applied,
                new PowerJournalPayload(
                    reactivationIntent.Payload.Target,
                    PowerInactiveReason.None),
                reactivationIntent.Generation.Next(),
                started.AddMinutes(4));
            PowerJournal restorePending = reapplied.TransitionTo(
                PowerJournalState.RestorePending,
                new PowerJournalPayload(
                    reapplied.Payload.Target,
                    PowerInactiveReason.None),
                reapplied.Generation.Next(),
                started.AddMinutes(5));
            Check.Equal((ulong)6, restorePending.Generation.Value);
            Check.Equal(
                PowerReconciliationAction.ActivateOriginal,
                PowerRecoveryPolicy.ForRestorePending(
                    PowerOwnedSchemeState.ExactOwned,
                    true,
                    PowerActiveSchemeRelation.Owned));
            Check.Equal(
                PowerReconciliationAction.CompleteRetainedOriginal,
                PowerRecoveryPolicy.ForRestorePending(
                    PowerOwnedSchemeState.ExactOwned,
                    true,
                    PowerActiveSchemeRelation.Original));
            Check.Equal(
                PowerReconciliationAction.RetainExternalSelection,
                PowerRecoveryPolicy.ForRestorePending(
                    PowerOwnedSchemeState.ExactOwned,
                    true,
                    PowerActiveSchemeRelation.External));

            PowerJournal restored = restorePending.TransitionTo(
                PowerJournalState.InactiveRetained,
                new PowerJournalPayload(
                    restorePending.Payload.Target,
                    PowerInactiveReason.OriginalAlreadyActive),
                restorePending.Generation.Next(),
                started.AddMinutes(6));
            Check.Equal((ulong)7, restored.Generation.Value);
            Check.Equal(owned, restored.Payload.Target.OwnedSchemeId);
            Check.Equal(
                PowerInactiveReason.OriginalAlreadyActive,
                restored.Payload.InactiveReason);
        }

        private static void PowerRecoveryPolicyFailsClosed()
        {
            Check.Equal(
                PowerReconciliationAction.Conflict,
                PowerRecoveryPolicy.ForCreating(
                    (PowerOwnedSchemeState)255,
                    true));
            Check.Equal(
                PowerReconciliationAction.Conflict,
                PowerRecoveryPolicy.ForApplied(
                    PowerOwnedSchemeState.ExactOwned,
                    true,
                    (PowerActiveSchemeRelation)255));
            Check.Equal(
                PowerReconciliationAction.Conflict,
                PowerRecoveryPolicy.ForRestorePending(
                    PowerOwnedSchemeState.ForeignOrDiverged,
                    true,
                    PowerActiveSchemeRelation.Owned));
        }

        private static void TerminalStatusReadersRequireExactLiveState()
        {
            Check.Equal(
                ManagedResourceState.Installed,
                EdidStatusReader.ClassifyTerminalState(
                    EdidJournalState.Installed,
                    EdidLiveOverrideState.ExactOwned));
            Check.Equal(
                ManagedResourceState.Conflict,
                EdidStatusReader.ClassifyTerminalState(
                    EdidJournalState.Installed,
                    EdidLiveOverrideState.Absent));
            Check.Equal(
                ManagedResourceState.Conflict,
                EdidStatusReader.ClassifyTerminalState(
                    EdidJournalState.Installed,
                    EdidLiveOverrideState.ForeignOrInvalid));
            Check.Equal(
                ManagedResourceState.Restored,
                EdidStatusReader.ClassifyTerminalState(
                    EdidJournalState.Restored,
                    EdidLiveOverrideState.Absent));
            Check.Equal(
                ManagedResourceState.Conflict,
                EdidStatusReader.ClassifyTerminalState(
                    EdidJournalState.Restored,
                    EdidLiveOverrideState.ExactOwned));

            Check.Equal(
                ManagedResourceState.Installed,
                PowerStatusReader.ClassifyTerminalState(
                    PowerJournalState.Applied,
                    PowerOwnedSchemeState.ExactOwned,
                    true));
            Check.Equal(
                ManagedResourceState.RecoveryRequired,
                PowerStatusReader.ClassifyTerminalState(
                    PowerJournalState.Applied,
                    PowerOwnedSchemeState.ExactOwned,
                    false));
            Check.Equal(
                ManagedResourceState.Conflict,
                PowerStatusReader.ClassifyTerminalState(
                    PowerJournalState.Applied,
                    PowerOwnedSchemeState.ForeignOrDiverged,
                    true));
            Check.Equal(
                ManagedResourceState.Restored,
                PowerStatusReader.ClassifyTerminalState(
                    PowerJournalState.InactiveRetained,
                    PowerOwnedSchemeState.ExactOwned,
                    false));
            Check.Equal(
                ManagedResourceState.RecoveryRequired,
                PowerStatusReader.ClassifyTerminalState(
                    PowerJournalState.InactiveRetained,
                    PowerOwnedSchemeState.ExactOwned,
                    true));
        }

        private static void PowerOwnershipIncludesLiveSettings()
        {
            Guid original =
                Guid.Parse("C9B9AE0E-D75A-4F22-AE4D-146BA8264CD1");
            Guid owned =
                Guid.Parse("AD7D28E2-7E8F-4B38-A35B-A84DA9239900");
            PowerTargetIdentity target = new PowerTargetIdentity(
                original,
                owned,
                PowerPresetId.Cool,
                PowerManagedSettings.ComputeManagedSettingsHash(PowerPreset.Cool));
            PowerPresetDefinition preset =
                PowerPresetCatalog.Get(PowerPreset.Cool);
            uint[] expectedAc =
            {
                preset.MinimumProcessorAc,
                preset.MaximumProcessorAc,
                (uint)preset.BoostModeAc,
                preset.EnergyPreferenceAc,
                preset.CoolingPolicyAc
            };
            uint[] expectedDc =
            {
                preset.MinimumProcessorDc,
                preset.MaximumProcessorDc,
                (uint)preset.BoostModeDc,
                preset.EnergyPreferenceDc,
                preset.CoolingPolicyDc
            };
            int settingIndex = 0;

            TryReadPowerSchemeName readName = delegate(
                Guid scheme,
                out string name)
            {
                Check.Equal(owned, scheme);
                name = PowerSchemeNaming.OwnedFriendlyName(
                    PowerPreset.Cool,
                    owned);
                return true;
            };
            TryReadPowerSettingValues readExactSetting = delegate(
                Guid scheme,
                Guid setting,
                out uint ac,
                out uint dc)
            {
                Check.Equal(owned, scheme);
                Check.That(setting != Guid.Empty, "Managed setting GUID is empty.");
                ac = expectedAc[settingIndex];
                dc = expectedDc[settingIndex];
                settingIndex++;
                return true;
            };

            Check.Equal(
                PowerOwnedSchemeState.ExactOwned,
                PowerManagedSettings.ClassifyOwnedScheme(
                    target,
                    readName,
                    readExactSetting));
            Check.Equal(expectedAc.Length, settingIndex);

            settingIndex = 0;
            TryReadPowerSettingValues readDivergedSetting = delegate(
                Guid scheme,
                Guid setting,
                out uint ac,
                out uint dc)
            {
                ac = expectedAc[settingIndex];
                dc = expectedDc[settingIndex];
                if (settingIndex == 2)
                {
                    dc++;
                }
                settingIndex++;
                return true;
            };
            Check.Equal(
                PowerOwnedSchemeState.ForeignOrDiverged,
                PowerManagedSettings.ClassifyOwnedScheme(
                    target,
                    readName,
                    readDivergedSetting));
            Check.Equal(3, settingIndex);

            Check.Equal(
                PowerOwnedSchemeState.Missing,
                PowerManagedSettings.ClassifyOwnedScheme(
                    target,
                    delegate(Guid scheme, out string name)
                    {
                        name = null;
                        return false;
                    },
                    readExactSetting));

            Check.Equal(
                PowerOwnedSchemeState.ForeignOrDiverged,
                PowerManagedSettings.ClassifyOwnedScheme(
                    target,
                    delegate(Guid scheme, out string name)
                    {
                        name = "Foreign scheme";
                        return true;
                    },
                    readExactSetting));

            PowerTargetIdentity stalePolicy = new PowerTargetIdentity(
                original,
                owned,
                PowerPresetId.Cool,
                Sha256Digest.Compute(new byte[] { 1, 2, 3 }));
            Check.Equal(
                PowerOwnedSchemeState.ForeignOrDiverged,
                PowerManagedSettings.ClassifyOwnedScheme(
                    stalePolicy,
                    readName,
                    readExactSetting));
        }

        private static void PowerPresetSwitchReusesOwnedScheme()
        {
            DateTime now = new DateTime(
                2026,
                7,
                30,
                13,
                0,
                0,
                DateTimeKind.Utc);
            Guid original =
                Guid.Parse("A4C8EAA3-D4B7-49E4-A61C-92208D0929C1");
            Guid owned =
                Guid.Parse("7B3226C0-E27D-4F6B-8DB4-204F5D71FA92");
            PowerTargetIdentity cool = new PowerTargetIdentity(
                original,
                owned,
                PowerPresetId.Cool,
                Sha256Digest.Compute(new byte[] { 1, 2, 3 }));
            PowerJournal applied = new PowerJournal(
                JournalOperationId.NewId(),
                new JournalGeneration(4),
                now,
                now,
                PowerJournalState.Applied,
                new PowerJournalPayload(
                    cool,
                    PowerInactiveReason.None));
            PowerTargetIdentity normal = new PowerTargetIdentity(
                original,
                owned,
                PowerPresetId.Normal,
                Sha256Digest.Compute(new byte[] { 4, 5, 6 }));

            PowerJournal switching = applied.TransitionTo(
                PowerJournalState.Creating,
                new PowerJournalPayload(
                    normal,
                    PowerInactiveReason.None),
                applied.Generation.Next(),
                now.AddSeconds(1));
            Check.Equal(PowerJournalState.Creating, switching.State);
            Check.Equal(owned, switching.Payload.Target.OwnedSchemeId);
            Check.Equal(
                PowerPresetId.Normal,
                switching.Payload.Target.Preset);

            PowerJournal switched = switching.TransitionTo(
                PowerJournalState.Applied,
                switching.Payload,
                switching.Generation.Next(),
                now.AddSeconds(2));
            Check.Equal(PowerJournalState.Applied, switched.State);
            Check.Equal(
                PowerPresetId.Normal,
                switched.Payload.Target.Preset);

            PowerTargetIdentity replacement = new PowerTargetIdentity(
                original,
                Guid.Parse("674301A9-DB0D-43F9-8672-E16EF4EA4302"),
                PowerPresetId.MaximumBattery,
                Sha256Digest.Compute(new byte[] { 7, 8, 9 }));
            Check.Throws<ArgumentException>(
                delegate
                {
                    applied.TransitionTo(
                        PowerJournalState.Creating,
                        new PowerJournalPayload(
                            replacement,
                            PowerInactiveReason.None),
                        applied.Generation.Next(),
                        now.AddSeconds(1));
                });
        }

        private static void InvalidChecksumRejected()
        {
            var invalid = CreateOriginal().ToByteArray();
            invalid[127] ^= 0x01;
            Check.False(EdidBaseBlock.HasValidChecksum(invalid));
            Check.Throws<FormatException>(
                delegate
                {
                    new EdidBaseBlock(invalid);
                });
        }

        private static HardwareSnapshot CreateKnownHardware(EdidBaseBlock edid)
        {
            return new HardwareSnapshot(
                "Apple Inc.",
                "MacBookPro16,1",
                true,
                "MONITOR\\APPA044\\REDACTED",
                edid,
                "AMD Radeon Pro 5300M",
                "PCI\\VEN_1002&DEV_7340&SUBSYS_REDACTED",
                "30.0.13045.22003");
        }

        private static EdidBaseBlock CreateOriginal()
        {
            return EdidBaseBlock.ParseHex(ReviewedAppa044Edid);
        }

        private static void SetOccupiedMonitorDescriptor(
            byte[] edid,
            int descriptorIndex,
            byte tag)
        {
            var offset = EdidBaseBlock.FirstDescriptorOffset +
                (descriptorIndex * DetailedTiming.EncodedLength);
            Array.Clear(edid, offset, DetailedTiming.EncodedLength);
            edid[offset + 3] = tag;
        }
    }
}
