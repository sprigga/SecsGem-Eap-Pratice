# S5F5R - List Alarms Request

**Direction:** Sent by Host Only

**Comment:** Host sends zero length item for all, otherwise ALID vector

---

Format:

[ALIDVECTOR](http://hume.com/secs/items.html#ALIDVECTOR)

```csharp
    // S5F5R C# Receive message - add next line to setup
    //SecsPort sp=your_SecsPort;
    sp.MessageTypeAdd( 5, 5, new SecsMsgReceiveDelegate(recv_S5F5R));

// receive method
void recv_S5F5R(object sender, int stream, int function, bool send_reply, int transID, string TSN_data, string header) {
    SecsPort sp = (SecsPort)sender;
    bool ok=true;
    while (ok) {   // break out of loop on error
        // expect ALIDVECTOR
        // variables for data items and parsing
        uint [] ALIDVECTOR;  	// U4:n (varies)  alarm ID vector
        string [] list0;
        list0 = SecsPort.ListSplit(TSN_data);
        if (list0.Length < 1) { ok = false; break; }
        ALIDVECTOR = new uint[list0.Length-1];
        for(int i=0; i < ALIDVECTOR.Length; i++) {
            ALIDVECTOR[i] = uint.Parse(list0[1+i]);
            }
        if (send_reply) {
            string reply; // TBD create reply
            sp.SendReply(5, 6, transID, reply);
            }
        return;
        } // end while(ok)
    // bad data
    sp.SendS9(7, header);
    } // end recv_S5F5R
```
