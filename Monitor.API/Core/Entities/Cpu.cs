using System.Management;
using Monitor.API.Api.DataTransfers;
using Monitor.API.Core.SystemQueries;

namespace Monitor.API.Core.Entities;

internal class Cpu
{
    public UInt16 Architecture { get; private set; }
    public string Manufacturer { get; private set; }
    public string Name { get; private set; }
    public UInt32 MaxClockSpeed { get; private set; }
    public UInt32 CurrentClockSpeed { get; private set; }
    public UInt32 NumbersOfCores { get; private set; }
    public UInt16 Family { get; private set; }
    public UInt32 Threads { get; private set; } 

    #region Constructors

    private Cpu(CpuBuildObject payload)
    {
        Architecture = payload.Architecture;
        Manufacturer = payload.Manufacturer;
        Name = payload.Name;
        MaxClockSpeed = payload.MaxClockSpeed;
        CurrentClockSpeed = payload.CurrentClockSpeed;
        Family = payload.Family;
        NumbersOfCores = payload.NumbersOfCores;
        Threads = payload.Threads;
    }

    #endregion

    #region Build

    public static Cpu BuildCpuObject(CpuBuildObject payload)
    {
        return new Cpu(payload);
    }

    #endregion

    #region Methods
    public static Cpu? Get()
    {
        using ManagementObjectSearcher searcher = new ManagementObjectSearcher(
            RootQuery.Root,
            CpuQueries.Standard,
            new System.Management.EnumerationOptions(
            null, System.TimeSpan.MaxValue,
            1, true, false, true,
            true, false, true, true));

        Cpu cpu = null;

        foreach (ManagementObject service in searcher.Get())
        {
            UInt32 maxClockSpeed = (UInt32)service["MaxClockSpeed"];
            UInt32 currentClockSpeed = (UInt32)service["CurrentClockSpeed"];
            string procName = (string)service["Name"];
            string manufacturer = (string)service["Manufacturer"];
            UInt16 arch = (UInt16)service["Architecture"];
            UInt16 family = (UInt16)service["Family"];
            UInt32 numberOfCores = (UInt32)service["NumberOfCores"];
            UInt32 threads = (UInt32)service["ThreadCount"];

            cpu = Cpu.BuildCpuObject(new CpuBuildObject
            {
                Architecture = arch,
                MaxClockSpeed = maxClockSpeed,
                CurrentClockSpeed = currentClockSpeed,
                Manufacturer = manufacturer,
                Name = procName,
                Family = family,
                NumbersOfCores = numberOfCores,
                Threads = threads
            });
        }

        return cpu;
    }

    public CpuInfo GetInformation()
    {
        return new CpuInfo
        {
            Architecture = this.Architecture,
            MaxClockSpeed = this.MaxClockSpeed,
            CurrentClockSpeed = this.CurrentClockSpeed,
            Manufacturer = this.Manufacturer,
            Name = this.Name,
            Family = this.Family,
            NumbersOfCores = this.NumbersOfCores,
            Threads = this.Threads
        };
    }

    public string GetInformationString()
    {
        CpuInfo info = GetInformation();
        return $"Manufacturer: {info.Manufacturer} | " +
        $"Architecture: {GetCpuArchitecture()} | " +
        $"current clock speed: {info.CurrentClockSpeed} | " +
        $"clock speed: {info.MaxClockSpeed} | " +
        $"name: {info.Name} | " +
        $"Numbers of cores: {info.NumbersOfCores} | " +
        $"Family: {GetCpuFamily()}";
    }

    #endregion

    #region Private Methods

    private string GetCpuArchitecture()
    {
        return CpuBehaviors.GetCpuArchicture(this.Architecture);
    }

    private string GetCpuFamily()
    {
        return CpuBehaviors.GetCpuFamily(this.Family);
    }

    #endregion

    #region Mappers 

    public CpuData Map()
    {
        return new CpuData
        {
            Architecture = GetCpuArchitecture(),
            CurrentClockSpeed = this.CurrentClockSpeed,
            Family = GetCpuFamily(),
            Manufacturer = this.Manufacturer,
            MaxClockSpeed = this.MaxClockSpeed,
            Name = this.Name,
            NumbersOfCores = this.NumbersOfCores,
            Threads = this.Threads
        };
    }

    #endregion

}

internal struct CpuInfo
{
    public UInt16 Architecture { get; set; }
    public string Manufacturer { get; set; }
    public string Name { get; set; }
    public UInt32 MaxClockSpeed { get; set; }
    public UInt32 CurrentClockSpeed { get; set; }
    public UInt32 NumbersOfCores { get; set; }
    public UInt16 Family { get; set; }
    public UInt32 Threads { get; set; } 
}

internal struct CpuBuildObject
{
    public UInt16 Architecture { get; set; }
    public string Manufacturer { get; set; }
    public string Name { get; set; }
    public UInt32 MaxClockSpeed { get; set; }
    public UInt32 CurrentClockSpeed { get; set; }
    public UInt32 NumbersOfCores { get; set; }
    public UInt16 Family { get; set; }
    public UInt32 Threads { get; set; } 
}

internal static class CpuBehaviors
{
    public static string GetCpuArchicture(UInt16 arch)
    {
        return arch switch
        {
            0 => "x86",
            1 => "MIPS",
            2 => "Alfa",
            3 => "PowerPc",
            5 => "ARM",
            6 => "ia64",
            9 => "x64",
            12 => "ARM64",
            _ => throw new ArgumentException("Architecture not found!"),
        };
    }
    public static string GetCpuFamily(UInt16 familyCode)
    {
        return familyCode switch
        {
            1 => "Others",
            2 => "Unknow",
            3 => "8086",
            4 => "80286",
            5 => "80386",
            6 => "80486",
            7 => "8087",
            8 => "80287",
            9 => "80387",
            10 => "80487",
            11 => "Pentium",
            12 => "Pentium Pro",
            13 => "Pentium II",
            14 => "Pentium MMX",
            15 => "Celeron",
            16 => "Pentium II Xeon",
            17 => "Pentium III",
            18 => "M1",
            19 => "M2",
            20 => "Intel Celeron M",
            21 => "Intel Pentium 4 HT",
            24 => "AMD K5",
            25 => "AMD K6",
            26 => "AMD K6-2",
            27 => "AMD K6-3",
            28 => "AMD Athlon",
            29 => "AMD Duron",
            30 => "AMD29000",
            31 => "AMD K6-2+",
            32 => "Power PC Family",
            33 => "Power PC 601",
            34 => "Power PC 603",
            35 => "Power PC 603+",
            36 => "Power PC 604",
            37 => "Power PC 620",
            38 => "Power PC X704",
            39 => "Power PC 750",
            40 => "Intel Core Duo",
            41 => "Intel Core Duo Mobile",
            42 => "Intel Core Solo Mobile",
            43 => "Intel Atom",
            48 => "Alpha",
            49 => "Alpha 21064",
            50 => "Alpha 21066",
            51 => "Alpha 21164",
            52 => "Alpha 21164PC",
            53 => "Alpha 21164a",
            54 => "Alpha 21264",
            55 => "Alpha 21364",
            56 => "AMD Turion II Ultra Dual-Core Mobile",
            57 => "AMD Turion II Dual-Core Mobile",
            58 => "AMD Athlon II Dual-Core Mobile",
            59 => "AMD Opteron 6100",
            60 => "AMD Opteron 4100",
            64 => "MIPS",
            65 => "MIPS R4000",
            66 => "MIPS R4200",
            67 => "MIPS R4400",
            68 => "MIPS R4600",
            69 => "MIPS R10000",
            80 => "SPARC",
            81 => "SuperSPARC",
            82 => "microSPARC II",
            83 => "microSPARC IIep",
            84 => "UltraSPARC",
            85 => "UltraSPARC II",
            86 => "UltraSPARC IIi",
            87 => "UltraSPARC III",
            88 => "UltraSPARC IIIi",
            96 => "68040",
            97 => "68xxx",
            98 => "68000",
            99 => "68010",
            100 => "68020",
            101 => "68030",
            112 => "Hobbit",
            120 => "Crusoe TM5000",
            121 => "Crusoe TM3000",
            122 => "Efficeon TM8000",
            128 => "Weitek",
            130 => "Intel Itanium",
            131 => "AMD Athlon 64",
            132 => "AMD Opteron",
            133 => "AMD Sempron",
            134 => "AMD Turion 64",
            135 => "AMD Opteron Dual-Core",
            136 => "AMD Athlon 64 X2",
            137 => "AMD Turion 64 X2",
            138 => "AMD Opteron Quad-Core",
            139 => "AMD Opteron Third Generation",
            140 => "AMD Phenom FX Quad-Core",
            141 => "AMD Phenom X4 Quad-Core",
            142 => "AMD Phenom X2 Dual-Core",
            143 => "AMD Athlon X2 Dual-Core",
            144 => "PA-RISC",
            145 => "PA-RISC 8500",
            146 => "PA-RISC 8000",
            147 => "PA-RISC 7300LC",
            148 => "PA-RISC 7200",
            149 => "PA-RISC 7100LC",
            150 => "PA-RISC 7100",
            160 => "V30",
            161 => "Intel Xeon Quad-Core 3200",
            162 => "Intel Xeon Dual-Core 3000",
            163 => "Intel Xeon Quad-Core 5300",
            164 => "Intel Xeon Dual-Core 5100",
            165 => "Intel Xeon Dual-Core 5000",
            166 => "Intel Xeon Dual-Core LV",
            167 => "Intel Xeon Dual-Core ULV",
            168 => "Intel Xeon Dual-Core 7100",
            169 => "Intel Xeon Quad-Core 5400",
            170 => "Intel Xeon Quad-Core",
            171 => "Intel Xeon Dual-Core 5200",
            172 => "Intel Xeon Dual-Core 7200",
            173 => "Intel Xeon Quad-Core 7300",
            174 => "Intel Xeon Quad-Core 7400",
            175 => "Intel Xeon Multi-Core 7400",
            176 => "Pentium III Xeon",
            177 => "Pentium III Intel SpeedStep",
            178 => "Pentium 4",
            179 => "Intel Xeon",
            180 => "AS400",
            181 => "Intel Xeon MP",
            182 => "AMD Athlon XP",
            183 => "AMD Athlon MP",
            184 => "Intel Itanium 2",
            185 => "Intel Pentium M",
            186 => "Intel Celeron D",
            187 => "Intel Pentium D",
            188 => "Intel Pentium Extreme Edition",
            189 => "Intel Core Solo",
            190 => "AMD K7",
            191 => "Intel Core 2 Duo",
            192 => "Intel Core 2 Solo",
            193 => "Intel Core 2 Extreme",
            194 => "Intel Core 2 Quad",
            195 => "Intel Core 2 Extreme Mobile",
            196 => "Intel Core 2 Duo Mobile",
            197 => "Intel Core 2 Solo Mobile",
            198 => "Intel Core i7",
            199 => "Intel Celeron Dual-Core",
            200 => "S/390 e zSeries",
            201 => "ESA/390 G4",
            202 => "ESA/390 G5",
            203 => "ESA/390 G6",
            204 => "z/Architecture",
            205 => "Intel Core i5",
            206 => "Intel Core i3",
            207 => "Intel Core i9",
            210 => "VIA C7-M",
            211 => "VIA C7-D",
            212 => "VIA C7",
            213 => "VIA Eden",
            214 => "Intel Xeon Multi-Core",
            215 => "Intel Xeon Dual-Core 3xxx",
            216 => "Intel Xeon Quad-Core 3xxx",
            217 => "VIA Nano",
            218 => "Intel Xeon Dual-Core 5xxx",
            219 => "Intel Xeon Quad-Core 5xxx",
            221 => "Intel Xeon Dual-Core 7xxx",
            222 => "Intel Xeon Quad-Core 7xxx",
            223 => "Intel Xeon Multi-Core 7xxx",
            224 => "Intel Xeon Multi-Core 3400",
            230 => "AMD Quad-Core",
            231 => "AMD Phenom Triple-Core",
            232 => "AMD Turion Ultra Dual-Core Mobile",
            233 => "AMD Turion Dual-Core Mobile",
            234 => "AMD Athlon Dual-Core",
            235 => "AMD Sempron SI",
            236 => "AMD Phenom II",
            237 => "AMD Athlon II",
            238 => "AMD Opteron Six-Core",
            239 => "AMD Sempron M",
            250 => "i860",
            251 => "i960",
            254 => "Reservado (Extensão SMBIOS)",
            255 => "Reservado (Conteúdo Flash Não Inicializado - Lo)",
            260 => "SH-3",
            261 => "SH-4",
            280 => "ARM",
            281 => "StrongARM",
            300 => "6x86",
            301 => "MediaGX",
            302 => "MII",
            320 => "WinChip",
            350 => "DSP",
            500 => "Processador de Vídeo",
            65534 => "Reserved (Atribuição Futura)",
            65535 => "Reserved (Conteúdo Flash Não Inicializado - Hi)",
            _ => "Desconhecido"
        };
    }
}