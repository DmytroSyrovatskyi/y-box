export const templates = {
  // --- PERSONAL COMPUTER ---
  personalcomputer: {
    topFields: [
      'processor',
      'processor_series', 
      'video_card',
      'memory_config', 
      'ram_capacity', 
      'ssd',
      'hdd'
    ],
    tableFields: [
      'processor',
      'processor_series',
      'cpu_cores',
      'cpu_threads',
      'frequency', 
      'video_card',
      'multi_monitor',
      'memory_config', 
      'ram',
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
    topFields: [
      'series', 
      'socket', 
      'frequency', 
      'threads'
    ],
    tableFields: [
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
    topFields: [
      'model', 
      'series', 
      'memory_config', 
      'memory_type'
    ],
    tableFields: [
      'model', 
      'series', 
      'base_clock', 
      'boost_clock', 
      'memory_config', 
      'memory_type',
      'multi_monitor', 
      'max_temperature'
    ],
  },

  // --- RAM ---
  ram: {
    topFields: [
      'memory_type',    
      'total_capacity', 
      'clock_speed',   
      'cas_latency'     
    ],
    tableFields: [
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

  // --- PC CASE (Obudowa) ---
  case: {
    topFields: [
      'case_type',             
      'motherboard_standards',
      'side_panel',      
      'color'
    ],
    tableFields: [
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

// --- STORAGE (Disk) - FINAL MATCH WITH BACKEND ---
  disk_hdd: {
    topFields: [
      'type',             // SSD / HDD
      'capacity',         // e.g. 1TB
      'disk_interface',   // SATA / M.2
      'max_read_speed'    // Speed
    ],
    tableFields: [
      'type',
      'capacity',
      'form_factor',
      'disk_interface',
      'max_read_speed',
      'max_write_speed',
      'rotation_speed',   
      'cache_mb',
      'iops_read_write',   
      'color'
    ]
  },
  disk_ssd: {
    topFields: [
      'type',             // SSD / HDD
      'capacity',         // e.g. 1TB
      'disk_interface',   // SATA / M.2
      'max_read_speed'    // Speed
    ],
    tableFields: [
      'type',
      'capacity',
      'form_factor',
      'disk_interface',
      'max_read_speed',
      'max_write_speed',
      'iops_read_write',
      'tbw_limit',
      'reliability_mtbf',
      'radiator',
      'technologies',
      'dimensions',
      'color'
    ]
  },

  // --- MOTHERBOARD ---
  motherboard: {
    topFields: [
      'socket',
      'chipset',
      'form_factor',
      'memory_slots'
    ],
    tableFields: [
      'model',
      'form_factor',
      'socket',
      'chipset',
      'cpu_support',
      'gaming_oriented',
      'backlight',
      'type',
      'memory_slots',
      'max_capacity',
      'standard_frequencies',
      'oc_frequencies',
      'm2_slots',
      'sata3',
      'pcie_x16',
      'pcie_x1',
      'raid_support',
      'multi_gpu',
      'audio',
      'lan',
      'wireless',
      'external',
      'internal_value'
    ]
  },

  // --- POWER SUPPLY ---
  powersupply: {
    topFields: [
      'power',
      'efficiency',
      'cabling',
      'standard'
    ],
    tableFields: [
      'standard',
      'power',
      'efficiency',
      'pfc',
      'cabling',
      'protection',
      'main',
      'cpu',
      'pci_e',
      'sata',
      'molex_fdd',
    ]
  },

// --- CPU COOLING ---
  cooling: {
    topFields: [
        'cooling_type',
        'tdp_rating',
        'fan_size',
        'radiator_size_mm'
    ],
    tableFields: [
        'cooling_type',
        'socket_amd',
        'socket_intel',
        'tdp_rating',
        'fan_count',
        'fan_size',
        'rotation_speed',
        'noise_level_max',
        'radiator_material',
        'radiator_size_mm',
        'heatpipes_count',
        'pump_connector',
        'mtbf',
        'backlight',
        'dimensions_mm',
        'weight_g',
        'warranty',
    ]
  }
};