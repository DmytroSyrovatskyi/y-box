/* Configuration for Storage (Disk) filters/sorting */
export const DiskSortBehavior = {
    // Disk Type
    type: [
        "SSD",
        "HDD"
    ],
    // Capacity
    capacity: [
        "250 GB",
        "256 GB",
        "500 GB",
        "512 GB",
        "1 TB",
        "2 TB",
        "4 TB",
        "8 TB"
    ],
    // Interface / Connector
    disk_interface: [
        "PCIe NVMe 4.0 x4",
        "PCIe NVMe 3.0 x4",
        "PCIe NVMe 5.0 x4",
        "SATA III"
    ],
    // Form Factor
    form_factor: [
        "M.2",
        "3.5\"",
        "2.5\""
    ],
    // Rotation Speed (Mostly for HDD)
    rotation_speed: [
        "5400 RPM",
        "7200 RPM",
        "-" // For SSDs
    ]
};