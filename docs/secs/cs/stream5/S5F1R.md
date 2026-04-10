# S5F1[R] - Alarm Report Send

**Direction:** Sent by Equipment Only

---

Format:

{L:3
[ALCD](http://hume.com/secs/items.html#ALCD)

[ALID](http://hume.com/secs/items.html#ALID)

[ALTX](http://hume.com/secs/items.html#ALTX) }

```csharp
    // S5F1 C# Receive message - add next line to setup
    //SecsHost sp=your_SecsHost;
    sp.MessageTypeAdd( 5, 1, new SecsMsgReceiveDelegate(recv_S5F1));

// receive method
void recv_S5F1(object sender, int stream, int function, bool send_reply, int transID, string TSN_data, string header) {
    SecsHost sp = (SecsHost)sender;
    bool ok=true;
    while (ok) {   // break out of loop on error
        // expect L:3 ALCD ALID ALTX
        // variables for data items and parsing
        int ALCD;  	// B:1 (always)  alarm code byte, >= 128 alarm is set, bit field use is deprecated
        string ALID;  	// U4:1 (varies)  Alarm type ID
        string ALTX;  	// A:120 (always)  alarm text, the length limit was recently raised from 40
        string [] list0;
        list0 = SecsPort.ListSplit(TSN_data);
        if (list0.Length != 4 || list0[0] != "L:3") { ok=false; break; }
        string [] list1;
        list1 = SecsPort.ListSplit(list0[1]);
        if (list1.Length < 1) { ok = false; break; }
        if (list1[0] != "B:1") { ok = false; break; }
        ALCD = sp.BinToInt(list1[1]);
        list1 = SecsPort.ListSplit(list0[2]);
        if (list1.Length < 1) { ok = false; break; }
        if (list1.Length == 2) { ALID = list1[1];} else { ALID = ""; }
        list1 = SecsPort.ListSplit(list0[3]);
        if (list1.Length < 1) { ok = false; break; }
        if (!list1[0].StartsWith("A:")) { ok = false; break; }
        if (list1.Length == 2) { ALTX = list1[1];} else { ALTX = ""; }
        if (send_reply) {
            string reply; // TBD create reply
            sp.SendReply(5, 2, transID, reply);
            }
        return;
        } // end while(ok)
    } // end recv_S5F1
```
