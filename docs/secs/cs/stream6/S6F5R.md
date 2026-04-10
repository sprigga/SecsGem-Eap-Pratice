# S6F5R - Multi-block Data Send Inquire

**Direction:** Sent by Equipment Only

---

Comment: for SECS-I and S6F3 F9 F11 and F13, not required for HSMS

Format:

{L:2
[DATAID](http://hume.com/secs/items.html#DATAID)

[DATALENGTH](http://hume.com/secs/items.html#DATALENGTH) }

```
    // S6F5R C# Receive message - add next line to setup
    //SecsHost sp=your_SecsHost;
    sp.MessageTypeAdd( 6, 5, new SecsMsgReceiveDelegate(recv_S6F5R));

// receive method
void recv_S6F5R(object sender, int stream, int function, bool send_reply, int transID, string TSN_data, string header) {
    SecsHost sp = (SecsHost)sender;
    bool ok=true;
    while (ok) {   // break out of loop on error
        // expect L:2 DATAID DATALENGTH
        // variables for data items and parsing
        string DATAID;  	// U4:1 (varies)  an identifier to correlate related messages
        string DATALENGTH;  	// U4:1 (varies)  total bytes of the message body
        string [] list0;
        list0 = SecsPort.ListSplit(TSN_data);
        if (list0.Length != 3 || list0[0] != "L:2") { ok=false; break; }
        string [] list1;
        list1 = SecsPort.ListSplit(list0[1]);
        if (list1.Length < 1) { ok = false; break; }
        if (list1.Length == 2) { DATAID = list1[1];} else { DATAID = ""; }
        list1 = SecsPort.ListSplit(list0[2]);
        if (list1.Length < 1) { ok = false; break; }
        if (list1.Length == 2) { DATALENGTH = list1[1];} else { DATALENGTH = ""; }
        if (send_reply) {
            string reply; // TBD create reply
            sp.SendReply(6, 6, transID, reply);
            }
        return;
        } // end while(ok)
    } // end recv_S6F5R
```
