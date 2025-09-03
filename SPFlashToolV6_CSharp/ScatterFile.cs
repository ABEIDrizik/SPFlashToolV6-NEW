using System;
using System.Collections.Generic;
using System.IO;

namespace SPFlashToolV6_CSharp
{
    public class ScatterFile
    {
        public List<Partition> Partitions { get; private set; }

        public ScatterFile()
        {
            Partitions = new List<Partition>();
        }

        public void Parse(string filePath)
        {
            Partitions.Clear();
            string[] lines = File.ReadAllLines(filePath);
            Partition currentPartition = null;

            foreach (string line in lines)
            {
                string trimmedLine = line.Trim();
                if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith("#"))
                {
                    continue; // Skip empty lines and comments
                }

                if (trimmedLine.StartsWith("partition_index:"))
                {
                    if (currentPartition != null && !string.IsNullOrEmpty(currentPartition.Name))
                    {
                        Partitions.Add(currentPartition);
                    }
                    currentPartition = new Partition();
                }
                else if (currentPartition != null && trimmedLine.Contains(":"))
                {
                    string[] parts = trimmedLine.Split(new[] { ':' }, 2);
                    string key = parts[0].Trim();
                    string value = parts[1].Trim();

                    switch (key)
                    {
                        case "partition_name":
                            currentPartition.Name = value;
                            break;
                        case "file_name":
                            currentPartition.FileName = value;
                            break;
                        case "is_download":
                            currentPartition.IsDownload = bool.Parse(value);
                            break;
                        case "linear_start_addr":
                            currentPartition.StartAddress = Convert.ToInt64(value, 16);
                            break;
                        case "partition_size":
                            currentPartition.Size = Convert.ToInt64(value, 16);
                            break;
                        case "region":
                            currentPartition.Region = value;
                            break;
                        case "storage":
                            currentPartition.Storage = value;
                            break;
                        case "operation_type":
                            currentPartition.OperationType = value;
                            break;
                    }
                }
            }

            if (currentPartition != null && !string.IsNullOrEmpty(currentPartition.Name))
            {
                Partitions.Add(currentPartition); // Add the last partition
            }
        }
    }
}
