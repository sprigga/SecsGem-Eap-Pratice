# S5F3[R] - Enable/Disable Alarm Send

**Direction:** Sent by Host Only

---

Format:

{L:2
[ALED](http://hume.com/secs/items.html#ALED)

[ALID](http://hume.com/secs/items.html#ALID) }

```csharp
    // S5F3 C# Receive message - add next line to setup
    //SecsPort sp=your_SecsPort;
    sp.MessageTypeAdd( 5, 3, new SecsMsgReceiveDelegate(recv_S5F3));

// receive method
void recv_S5F3(object sender, int stream, int function, bool send_reply, int transID, string TSN_data, string header) {
    SecsPort sp = (SecsPort)sender;
    bool ok=true;
    while (ok) {   // break out of loop on error
        // expect L:2 ALED ALID
        // variables for data items and parsing
        int ALED;  	// B:1 (always)  enable/disable alarm, 128 means enable, 0 disable
        string ALID;  	// U4:1 (varies)  Alarm type ID
        string [] list0;
        list0 = SecsPort.ListSplit(TSN_data);
        if (list0.Length != 3 || list0[0] != "L:2") { ok=false; break; }
        string [] list1;
        list1 = SecsPort.ListSplit(list0[1]);
        if (list1.Length < 1) { ok = false; break; }
        if (list1[0] != "B:1") { ok = false; break; }
        ALED = sp.BinToInt(list1[1]);
        list1 = SecsPort.ListSplit(list0[2]);
        if (list1.Length < 1) { ok = false; break; }
        if (list1.Length == 2) { ALID = list1[1];} else { ALID = ""; }
        if (send_reply) {
            string reply; // TBD create reply
            sp.SendReply(5, 4, transID, reply);
            }
        return;
        } // end while(ok)
    // bad data
    sp.SendS9(7, header);
    } // end recv_S5F3
```
