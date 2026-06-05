using MemoryApi;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CSModify
{
    public class ReadWrite
    {
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);


        private readonly Memory memory = new Memory();

        public bool btn_thirdperson = false;
        bool write_thirdperson = false;
        public bool btn_nightvision = false;
        bool write_nightvision = false;
        public int write_bright = 110;

        private CancellationTokenSource? cts;

        private bool running;
        public void Start()
        {
            memory.GetProcessHandle("hl");
            Debug.WriteLine(memory.GetProcessID());

            running = true;
            cts = new CancellationTokenSource();
            Task.Run(async () =>
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    ModifyMemory();
                    await Task.Delay(10);
                }
            }, cts.Token);
            Task.Run(async () =>
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    // 加延遲
                    int delay = 10;


                    //  具體的按鍵可以從這裡看:
                    //  https://learn.microsoft.com/zh-tw/windows/win32/inputdev/virtual-key-codes

                    if (GetAsyncKeyState(0x56) < 0)
                    {
                        write_thirdperson = true;
                        delay += 90;

                    }
                    else if (GetAsyncKeyState(0x56) == 0)
                    {
                        write_thirdperson = false;
                        delay += 90;
                    }

                    if (GetAsyncKeyState(0x4E) < 0)
                    {
                        write_nightvision = true;
                        delay += 90;
                    }

                    await Task.Delay(delay);
                }
            }, cts.Token);
        }
        public void Stop()
        {
            running = false;
            cts?.Cancel();
        }
        void ModifyMemory()
        {

            //  獲取模塊的地址+偏移來找到想要的地址
            long thirdperson = memory.GetBaseAddress("client.dll") + 0x131328;
            long nightvision = memory.GetBaseAddress("client.dll") + 0x12558C;


            //  第三人稱: Byte類型(從開關判斷), 所以這裡用ReadMemory讀長度1
            //  他會返回byte[], 所以加上[0]
            byte read_thirdperson = memory.ReadMemory(thirdperson, 1)[0];

            //  列印出來位址是否正常
            //Debug.WriteLine(read_thirdperson);

            //  如果form打勾且按下按鍵才寫
            if(btn_thirdperson && write_thirdperson)
            {
                memory.WriteMemory(thirdperson, new byte[] { 0x01 }[0]);
            }
            //  如果沒打勾就寫第一人稱(0 = 第一人稱)
            else
            {
                memory.WriteMemory(thirdperson, new byte[] { 0x00 }[0]);
            }

            if (btn_nightvision && write_nightvision)
            {
                //  按下一次切換一次
                write_nightvision = false;
                byte[] on = new byte[] { 0x01 };
                byte[] off = new byte[] { 0x00 };
                bool read_nightvision = memory.ReadMemory(nightvision, 1)[0] == on[0];
                
                //  如果是0x01就寫0x00, 0x00 = 0x01
                memory.WriteMemory(nightvision, read_nightvision ? off : on);

                //  亮度是+0x4 (就在開關旁邊)
                memory.WriteMemory(nightvision + 0x4, write_bright);
            }
        }
    }
}
