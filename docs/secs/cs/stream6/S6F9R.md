# S6F9R - Formatted Variable Send

**Direction:** Sent by Equipment Only

---

Comment: like S6F3 without names

Format:

{L:4
[PFCD](http://hume.com/secs/items.html#PFCD)

[DATAID](http://hume.com/secs/items.html#DATAID)

[CEID](http://hume.com/secs/items.html#CEID)

{L:n

{L:2

[DSID](http://hume.com/secs/items.html#DSID)

{L:m

[DVVAL](http://hume.com/secs/items.html#DVVAL)

}

 }

} }

```
    // S6F9 C# Receive message - add next line to setup
    //SecsHost sp=your_SecsHost;
    sp.MessageTypeAdd( 6, 9, new SecsMsgReceiveDelegate(recv_S6F9));

// receive method
void recv_S6F9(object sender, int stream, int function, bool send_reply, int transID, string TSN_data, string header) {
    SecsHost sp = (SecsHost)sender;
    bool ok=true;
    while (ok) {   // break out of loop on error
        // expect L:4 PFCD DATAID CEID {L:n {L:2 DSID {L:m DVVAL}}}
        // variables for data items and parsing
        int PFCD;  	// B:1 (always)  predefined form selector
        string DATAID;  	// U4:1 (varies)  an identifier to correlate related messages
        string CEID;  	// U4:1 (varies)  collection event identifier, GEM requires type Un
        string DSID;  	// A:n (varies)  data set ID, akin to a report type
        string DVVAL;  	// A:n (varies)  data value, any format including list
        string [] list0;
        list0 = SecsPort.ListSplit(TSN_data);
        if (list0.Length != 5 || list0[0] != "L:4") { ok=false; break; }
        string [] list1;
        list1 = SecsPort.ListSplit(list0[1]);
        if (list1.Length < 1) { ok = false; break; }
        if (list1[0] != "B:1") { ok = false; break; }
        PFCD = sp.BinToInt(list1[1]);
        list1 = SecsPort.ListSplit(list0[2]);
        if (list1.Length < 1) { ok = false; break; }
        if (list1.Length == 2) { DATAID = list1[1];} else { DATAID = ""; }
        list1 = SecsPort.ListSplit(list0[3]);
        if (list1.Length < 1) { ok = false; break; }
        if (list1.Length == 2) { CEID = list1[1];} else { CEID = ""; }
        list1 = SecsPort.ListSplit(list0[4]);
        if (list1.Length < 1) { ok=false; break; }
        int n;
        for(n=1; n < list1.Length; n++) {
            string [] list2;
            list2 = SecsPort.ListSplit(list1[n]);
            if (list2.Length != 3 || list2[0] != "L:2") { ok=false; break; }
            string [] list3;
            list3 = SecsPort.ListSplit(list2[1]);
            if (list3.Length < 1) { ok = false; break; }
            if (list3.Length == 2) { DSID = list3[1];} else { DSID = ""; }
            list3 = SecsPort.ListSplit(list2[2]);
            if (list3.Length < 1) { ok=false; break; }
            int m;
            for(m=1; m < list3.Length; m++) {
                string [] list4;
                list4 = SecsPort.ListSplit(list3[m]);
                if (list4.Length < 1) { ok = false; break; }
                if (list4.Length == 2) { DVVAL = list4[1];} else { DVVAL = ""; }
                }
            if (!ok) break;
            }
        if (!ok) break;
        if (send_reply) {
            string reply; // TBD create reply
            sp.SendReply(6, 10, transID, reply);
            }
        return;
        } // end while(ok)
    } // end recv_S6F9
```
