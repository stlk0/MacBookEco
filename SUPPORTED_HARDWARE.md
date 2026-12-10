# Supported hardware

Display changes are enabled only for hardware that matches a reviewed profile
exactly. Other systems remain diagnostic-only.

## MacBook Pro 16-inch, 2019

| Field | Verified value |
|---|---|
| SMBIOS model | `MacBookPro16,1` |
| Panel hardware ID | `APPA044` |
| Radeon Pro 5300M normalized EDID | `CDA0E18080DE8CAC744C66A5374A53CBBA1999115FA5FE2DBD949980649AF3F5` |
| Radeon Pro 5300M alternate EDID (`FAF4A9C1`) | `FAF4A9C16A6B394896D75DAA3280D84A61744EA07ED2F7CC21E6CFBCF1B4D2DF` |
| Radeon Pro 5300M alternate EDID (`235FB43D`) | `235FB43D444EEB6055EED98766FBA83F751998DA3F53068F06A2949744AB1EFF` |
| Radeon Pro 5300M alternate EDID (`AE80F34E`) | `AE80F34E61DF49EA7A6FFD30520C2B1C9C68C3CCF8FC629C2A4A0DAE36A28E7C` |
| Radeon Pro 5500M normalized EDID | `4B2EA0633F9C80C074E8F06E891B5F179444E0A417CD60AFBD190C732840B7EC` |
| Radeon Pro 5500M alternate EDID (`EBB24429`) | `EBB244295E5F8AE2BC31D6C13CFB99D84CCB66236E3B2F788CDA1C57AB2235E6` |
| Native mode | `3072x1920 @ 60 Hz` |
| GPU | AMD Radeon Pro 5300M or 5500M (`VEN_1002&DEV_7340`) |
| Tested Radeon Pro 5300M driver | `30.0.13045.22003` |
| Tested Radeon Pro 5500M driver | `26.20.13003.5002` |
| Added modes | 48 Hz and 60 Hz Eco (`60000/1001`, about 59.940 Hz) |
| 48 Hz DTD | `DC 91 00 50 C0 80 24 72 08 20 98 08 59 D7 10 00 00 1A` |
| 60 Hz Eco DTD | `20 92 00 50 C0 80 3C 70 08 20 98 08 59 D7 10 00 00 1A` |
| Pixel clocks | `373.40 MHz` at 48 Hz; `374.08 MHz` at 60 Hz Eco |

The model, panel, normalized original EDID, native timing, dimensions, and GPU
device ID must match. A different driver version produces a warning rather than
changing the reviewed timing.

The `EBB24429` panel encodes a different image size in its native DTD
(`00 E0 31` instead of `59 D7 10`). Its 48 Hz and 60 Hz Eco DTDs carry those
three bytes and are otherwise identical to the ones above.

The 60 Hz Eco mode is hardware-verified for the primary Radeon Pro 5300M profile
(`CDA0...F3F5`). It is selectable but marked experimental for the alternate
5300M and 5500M profiles. Every transition retains exact CCD signal read-back,
confirmation, and watchdog rollback.

Public diagnostics include a sanitized base-block fixture for proposing another
profile. Per-unit values and secondary descriptors are removed, the checksum is
recomputed, and the fixture retains the normalized profile identity without
exporting the raw EDID or DisplayID extension.

CPU presets are currently enabled only for SMBIOS `Apple Inc.` /
`MacBookPro16,1`. Unsupported Windows power settings are skipped and reported.

On other hardware, MacBook Eco may show discovery information and read-only
telemetry, but it will not install or generate a display timing.
