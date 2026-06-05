using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;

namespace MemoryApi
{
    public class Memory
    {
        // Good article for this source: https://www.codeproject.com/Articles/670373/Csharp-Read-Write-another-Process-Memory
        private IntPtr processHandle;
        private int processId;
        private int bytesWritten;
        private int bytesRead;

        [Flags]
        public enum MemoryProtection
        {
            PAGE_NOACCESS = 1,
            PAGE_READONLY = 2,
            PAGE_READWRITE = 4,
            PAGE_WRITECOPY = 8,
            PAGE_EXECUTE = 16,
            PAGE_EXECUTE_READ = 32,
            PAGE_EXECUTE_READWRITE = 64,
            PAGE_EXECUTE_WRITECOPY = 128,
            PAGE_GUARD = 256,
            PAGE_NOCACHE = 512
        }

        [Flags]
        public enum ProcessAccess
        {
            /// <summary>
            /// Required to create a thread.
            /// </summary>
            CreateThread = 0x0002,

            /// <summary>
            ///
            /// </summary>
            SetSessionId = 0x0004,

            /// <summary>
            /// Required to perform an operation on the address space of a process
            /// </summary>
            VmOperation = 0x0008,

            /// <summary>
            /// Required to read memory in a process using ReadProcessMemory.
            /// </summary>
            VmRead = 0x0010,

            /// <summary>
            /// Required to write to memory in a process using WriteProcessMemory.
            /// </summary>
            VmWrite = 0x0020,

            /// <summary>
            /// Required to duplicate a handle using DuplicateHandle.
            /// </summary>
            DupHandle = 0x0040,

            /// <summary>
            /// Required to create a process.
            /// </summary>
            CreateProcess = 0x0080,

            /// <summary>
            /// Required to set memory limits using SetProcessWorkingSetSize.
            /// </summary>
            SetQuota = 0x0100,

            /// <summary>
            /// Required to set certain information about a process, such as its priority class (see SetPriorityClass).
            /// </summary>
            SetInformation = 0x0200,

            /// <summary>
            /// Required to retrieve certain information about a process, such as its token, exit code, and priority class (see OpenProcessToken).
            /// </summary>
            QueryInformation = 0x0400,

            /// <summary>
            /// Required to suspend or resume a process.
            /// </summary>
            SuspendResume = 0x0800,

            /// <summary>
            /// Required to retrieve certain information about a process (see GetExitCodeProcess, GetPriorityClass, IsProcessInJob, QueryFullProcessImageName).
            /// A handle that has the PROCESS_QUERY_INFORMATION access right is automatically granted PROCESS_QUERY_LIMITED_INFORMATION.
            /// </summary>
            QueryLimitedInformation = 0x1000,

            /// <summary>
            /// Required to wait for the process to terminate using the wait functions.
            /// </summary>
            Synchronize = 0x100000,

            /// <summary>
            /// Required to delete the object.
            /// </summary>
            Delete = 0x00010000,

            /// <summary>
            /// Required to read information in the security descriptor for the object, not including the information in the SACL.
            /// To read or write the SACL, you must request the ACCESS_SYSTEM_SECURITY access right. For more information, see SACL Access Right.
            /// </summary>
            ReadControl = 0x00020000,

            /// <summary>
            /// Required to modify the DACL in the security descriptor for the object.
            /// </summary>
            WriteDac = 0x00040000,

            /// <summary>
            /// Required to change the owner in the security descriptor for the object.
            /// </summary>
            WriteOwner = 0x00080000,

            StandardRightsRequired = 0x000F0000,

            /// <summary>
            /// All possible access rights for a process object.
            /// </summary>
            AllAccess = StandardRightsRequired | Synchronize | 0xFFFF
        }

        [DllImport("kernel32.dll")]
        public static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern int WriteProcessMemory(IntPtr hProcess, long lpBaseAddress, byte[] lpBuffer, int dwSize, ref int lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern int WriteProcessMemory(IntPtr hProcess, long lpBaseAddress, int value, int dwSize, ref int lpNumberOfBytesWritten);

        [DllImport("kernel32.dll")]
        public static extern int ReadProcessMemory(IntPtr hProcess, int lpBaseAddress, byte[] lpBuffer, int dwSize, ref int lpNumberOfBytesRead);
        [DllImport("kernel32.dll")]
        public static extern int ReadProcessMemory(IntPtr hProcess, long lpBaseAddress, byte[] lpBuffer, int dwSize, ref int lpNumberOfBytesRead);

        [DllImport("kernel32.dll")]
        public static extern bool VirtualProtectEx(IntPtr hProcess, IntPtr lpAddress, UIntPtr dwSize, uint flNewProtect, out uint lpflOldProtect);

        [StructLayout(LayoutKind.Sequential)]
        public struct MEMORY_BASIC_INFORMATION
        {
            public IntPtr BaseAddress;
            public IntPtr AllocationBase;
            public uint AllocationProtect;
            public IntPtr RegionSize;
            public uint State;
            public uint Protect;
            public uint Type;
        }

        [DllImport("kernel32.dll")]
        public static extern IntPtr VirtualQueryEx(IntPtr hProcess, IntPtr lpAddress, out MEMORY_BASIC_INFORMATION lpBuffer, IntPtr dwLength);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CloseHandle(IntPtr hObject);

        public int GetBytesWritten()
        {
            return bytesWritten;
        }

        public bool CloseProcessHandle()
        {
            return CloseHandle(processHandle);
        }

        public IntPtr GetProcessHandle()
        {
            return processHandle;
        }

        public int GetProcessID()
        {
            return this.processId;
        }

        public Boolean GetProcessHandle(int PID)
        {
            try
            {
                System.Diagnostics.Process proc = System.Diagnostics.Process.GetProcessById(PID);
                this.processId = proc.Id;
                this.processHandle = OpenProcess((int)ProcessAccess.AllAccess, false, processId);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public Boolean GetProcessHandle(String procName)
        {
            try
            {
                // for search all processes by name
                foreach (System.Diagnostics.Process proc in System.Diagnostics.Process.GetProcessesByName(procName))
                {
                //take the first process 
                    this.processId = proc.Id;
                    this.processHandle = OpenProcess((int)ProcessAccess.AllAccess, false, this.processId);
                    return true;
                }
                return false;

            }
            catch
            {
                return false;
            }

        }

        /// <summary>
        /// Return a BaseAddress of module
        /// </summary>
        public long GetBaseAddress(String moduleName)
        {
            IntPtr baseAddress = IntPtr.Zero;
            try
            {
                foreach (ProcessModule PM in System.Diagnostics.Process.GetProcessById(processId).Modules)
                {
                    if (moduleName.ToLower() == PM.ModuleName.ToLower())
                        baseAddress = PM.BaseAddress;
                }
                return (long)baseAddress;
            }
            catch (Exception ex)
            {
                return (long)IntPtr.Zero;
            }
        }

        /// <summary>
        /// Changes the protection of the page with the specified starting address to PAGE_EXECUTE_READWRITE
        /// https://msdn.microsoft.com/en-us/library/windows/desktop/aa366786(v=vs.85).aspx
        /// </summary>
        public bool RemoveProtection(long lpBaseAddress)
        {
            uint oldProtect;
            return VirtualProtectEx(processHandle, new IntPtr(lpBaseAddress), new UIntPtr(2048), Convert.ToUInt32(MemoryProtection.PAGE_EXECUTE_READWRITE), out oldProtect);
        }

        public int WriteMemory(long lpBaseAddress, byte[] value)
        {
            // https://msdn.microsoft.com/en-us/library/bb383973.aspx
            // http://stackoverflow.com/questions/4271291/writeprocessmemory-with-an-int-value
            return WriteProcessMemory(processHandle, lpBaseAddress, value, value.Length, ref bytesWritten);
        }

        public int WriteMemory(long lpBaseAddress, String value)
        {
            // http://stackoverflow.com/questions/16072709/converting-string-to-byte-array-in-c-sharp
            var arr = Encoding.ASCII.GetBytes(value);
            return WriteProcessMemory(processHandle, lpBaseAddress, arr, arr.Length, ref bytesWritten);
        }

        public int WriteMemory(long lpBaseAddress, int value)
        {
            return WriteMemory(lpBaseAddress, BitConverter.GetBytes(value));
        }

        public int WriteMemory(long lpBaseAddress, float value)
        {
            return WriteMemory(lpBaseAddress, BitConverter.GetBytes(value));
        }

        public int WriteMemory(long lpBaseAddress, double value)
        {
            return WriteMemory(lpBaseAddress, BitConverter.GetBytes(value));
        }

        public int WriteMemory(long lpBaseAddress, byte value)
        {
            return WriteMemory(lpBaseAddress, new byte[] { value });
        }

        public int WriteMemoryPointer(long lpBaseAddress, int[] offsets, int value)
        {
            foreach (int offset in offsets)
            {
                lpBaseAddress = ReadInt32(lpBaseAddress);
                lpBaseAddress += offset;
            }
            return WriteMemory(lpBaseAddress, value);
        }

        /// <summary>
        /// Read a memory address value and return to array of bytes value
        /// </summary>
        public byte[] ReadMemory(long lpBaseAddress, int dwSize)
        {
            var buffer = new byte[dwSize];
            ReadProcessMemory(processHandle, lpBaseAddress, buffer, buffer.Length, ref bytesRead);
            return buffer;
        }

        /// <summary>
        /// Return a memory address and return to int value
        /// </summary>
        public int ReadInt32(long lpBaseAddress)
        {
            // http://www.pinvoke.net/default.aspx/kernel32.readprocessmemory
            byte[] buffer = new byte[8];
            ReadProcessMemory(processHandle, lpBaseAddress, buffer, 4, ref bytesRead);
            return BitConverter.ToInt32(buffer, 0);
        }

        /// <summary>
        /// Return a memory address and return to float or single value
        /// </summary>
        public Single ReadSingle(long lpBaseAddress)
        {
            // http://www.pinvoke.net/default.aspx/kernel32.readprocessmemory
            // http://stackoverflow.com/questions/30694922/modify-function-to-read-float-c-sharp
            byte[] buffer = new byte[8];
            ReadProcessMemory(processHandle, lpBaseAddress, buffer, 8, ref bytesRead);
            return BitConverter.ToSingle(buffer, 0); ;
        }

        /// <summary>
        /// Return a memory address and return to float or single value
        /// </summary>
        public float ReadFloat(long lpBaseAddress) //float and single is the same value, so we can use readSingle
        {
            return ReadSingle(lpBaseAddress);
        }

        /// <summary>
        /// Return a memory address and return to double value
        /// </summary>
        public Double ReadDouble(long lpBaseAddress)
        {
            byte[] buffer = new byte[8];
            ReadProcessMemory(processHandle, lpBaseAddress, buffer, 8, ref bytesRead);
            return BitConverter.ToDouble(buffer, 0); ;
        }

        /// <summary>
        /// Read a memory address and return to String
        /// </summary>
        public String ReadString(long lpBaseAddress, int length)
        {
            //http://stackoverflow.com/questions/1003275/how-to-convert-byte-to-string
            byte[] buffer = new byte[length];
            ReadProcessMemory(processHandle, lpBaseAddress, buffer, length, ref bytesRead);
            return System.Text.Encoding.UTF8.GetString(buffer); ;
        }

        /// <summary>
        /// Read memory pointer and return into int
        /// </summary>
        public int ReadMemoryPointerInt(long lpBaseAddress, int[] offsets)
        {
            foreach (int offset in offsets)
            {
                lpBaseAddress = ReadInt32(lpBaseAddress);
                lpBaseAddress += offset;
            }
            return ReadInt32(lpBaseAddress);
        }

        /// <summary>
        /// Return address
        /// </summary>
        public long GetPointerAddress(long lpBaseAddress, int[] offsets)
        {
            foreach (int offset in offsets)
            {
                lpBaseAddress = ReadInt32(lpBaseAddress);
                lpBaseAddress += offset;
            }
            return lpBaseAddress;
        }

        public long FindPatternAddress(byte[] pattern)
        {
            if (processHandle == IntPtr.Zero || pattern == null || pattern.Length == 0)
                return 0;

            long address = 0;
            var infoSize = (IntPtr)Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION));

            while (true)
            {
                MEMORY_BASIC_INFORMATION info;
                var queryResult = VirtualQueryEx(processHandle, new IntPtr(address), out info, infoSize);
                if (queryResult == IntPtr.Zero)
                    break;

                long regionBase = info.BaseAddress.ToInt64();
                long regionSize = info.RegionSize.ToInt64();
                long nextAddress = regionBase + regionSize;

                bool committed = info.State == 0x1000;
                bool guarded = (info.Protect & (uint)MemoryProtection.PAGE_GUARD) != 0;
                bool noAccess = (info.Protect & (uint)MemoryProtection.PAGE_NOACCESS) != 0;

                if (committed && !guarded && !noAccess && regionSize > 0 && regionSize <= int.MaxValue)
                {
                    try
                    {
                        var bytes = ReadMemory(regionBase, (int)regionSize);
                        var index = IndexOf(bytes, pattern);
                        if (index >= 0)
                            return regionBase + index;
                    }
                    catch
                    {
                        // Continue scanning when a region cannot be read.
                    }
                }

                if (nextAddress <= address)
                    break;

                address = nextAddress;
            }

            return 0;
        }

        private static int IndexOf(byte[] data, byte[] pattern)
        {
            if (data == null || pattern == null || pattern.Length == 0 || data.Length < pattern.Length)
                return -1;

            for (int i = 0; i <= data.Length - pattern.Length; i++)
            {
                bool matched = true;
                for (int j = 0; j < pattern.Length; j++)
                {
                    if (data[i + j] != pattern[j])
                    {
                        matched = false;
                        break;
                    }
                }

                if (matched)
                    return i;
            }

            return -1;
        }
    }
}
