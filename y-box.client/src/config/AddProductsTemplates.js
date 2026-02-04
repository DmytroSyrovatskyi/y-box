export const templates = {
    // --- PERSONAL COMPUTER (PC) ---
    personalcomputer: {
        Enters: [
            'processor',
            'processor_series',
            'cpu_cores',
            'cpu_threads',
            'frequency',
            'video_card',
            'multi_monitor',
            'memory_config',
            'ram',
            'ram_type',
            'ram_frequencies',
            'ram_capacity',
            'power_supply',
            'ssd',
            'hdd',
            'korpus'
        ],
    },

    // --- PROCESSOR ---
    processor: {
        Enters: [
            'company',
            'model_processora',
            'series',
            'socket',
            'cores',
            'threads',
            'frequency',
            'max_turbo_frequency',
            'memory_types',
            'max_memory_size',
            'power'
        ],
    },

    // --- VIDEO CARD ---
    videocard: {
        Enters: [
            'model',
            'series',
            'base_clock',
            'boost_clock',
            'memory_config',
            'memory_interface',
            'memory_type',
            'multi_monitor',
            'max_temperature'
        ],
    },

    // --- RAM ---
    ram: {
        Enters: [
            'series',
            'memory_type',
            'total_capacity',
            'module_capacity',
            'modules_count',
            'clock_speed',
            'transfer_rate',
            'cas_latency',
            'oc_profiles',
            'cooling',
            'ecc_support',
            'rgb',
            'color'
        ]
    },

    // --- PC CASE ---
    case: {
        Enters: [
            'case_type',
            'side_panel',
            'illumination',
            'motherboard_standards',
            'psu_standard',
            'internal_drive_bays',
            'expansion_slots',
            'max_gpu_length_mm',
            'max_cpu_cooler_height_mm',
            'max_fans_count',
            'installed_fans_count',
            'installed_fans_details',
            'controls',
            'connectors',
            'material',
            'color',
            'dimensions_mm',
            'weight_kg'
        ]
    },

    // --- STORAGE (Disk) ---
    disk: {
        Enters: [
            'type',
            'capacity_gb',
            'form_factor',
            'disk_interface',
            'cache_mb',
            'rotation_speed',
            'read_speed_max',
            'write_speed_max',
            'random_read_iops',
            'random_write_iops',
            'mtbf',
            'tbw',
            'has_radiator',
            'additional_info',
            'color',
            'dimensions'
        ]
    },

    // --- MOTHERBOARD ---
    motherboard: {
        Enters: [
            'Model',
            'Form_Factor',
            'Socket',
            'Chipset',
            'CPU_Support',
            'Gaming_Oriented',
            'Backlight',
            'Type',
            'Memory_Slots',
            'Max_Capacity',
            'Standard_Frequencies',
            'OC_Frequencies',
            'M2_Slots',
            'SATA3',
            'PCIe_x16',
            'PCIe_x1',
            'RAID_Support',
            'Multi_GPU',
            'Audio',
            'LAN',
            'Wireless',
            'External',
            'Internal'
        ]
    },

    // --- POWER SUPPLY (Charger) ---
    powersupply: {
        Enters: [
            'Standard',
            'Power',
            'Efficiency',
            'PFC',
            'Cabling',
            'Protection',
            'Main',
            'CPU',
            'PCI_E',
            'SATA',
            'Molex_FDD',
        ]
    },

    // --- COOLING ---
    cooling: {
        Enters: [
            'Cooling_Type',
            'Socket_AMD',
            'Socket_Intel',
            'TDP_Rating',
            'MTBF',
            'Radiator_Material',
            'Radiator_Size_mm',
            'Heatpipes_Count',
            'Pump_Connector',
            'Fan_Count',
            'Fan_Size',
            'Rotation_Speed',
            'Noise_Level_Max',
            'Backlight',
            'Dimensions_mm',
            'Weight_g',
            'Warranty',
        ]
    }
};