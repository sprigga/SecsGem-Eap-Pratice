# S6F3R - Discrete Variable Data Send

**Direction:** Sent by Equipment Only

---

Comment: Discrete implies event-based such as analysis completion. Use S2F15 to choose supported events.

Format:

{L:3
[DATAID](http://hume.com/secs/items.html#DATAID)

[CEID](http://hume.com/secs/items.html#CEID)

{L:n

{L:2

[DSID](http://hume.com/secs/items.html#DSID)

{L:m

{L:2

[DVNAME](http://hume.com/secs/items.html#DVNAME)

[DVVAL](http://hume.com/secs/items.html#DVVAL)

 }

}

 }

} }

```
    // S6F3 C# Receive message - add next line to setup
    //SecsHost sp=your_SecsHost;
    sp.MessageTypeAdd( 6, 3, new SecsMsgReceiveDelegate(recv_S6F3));

// receive method
void recv_S6F3(object sender, int stream, int function, bool send_reply, int transID, string TSN_data, string header) {
    SecsHost sp = (SecsHost)sender;
    bool ok=true;
    while (ok) {   // break out of loop on error
        // expect L:3 DATAID CEID {L:n {L:2 DSID {L:m {L:2 DVNAME DVVAL}}}}
        // variables for data items and parsing
        string DATAID;  	// U4:1 (varies)  an identifier to correlate related messages
        string CEID;  	// U4:1 (varies)  collection event identifier, GEM requires type Un
        string DSID;  	// A:n (varies)  data set ID, akin to a report type
        string DVNAME;  	// U4:1 (varies)  data value name, generically a VID, therefore GEM requires Un type
        string DVVAL;  	// A:n (varies)  data value, any format including list
        string [] list0;
        list0 = SecsPort.ListSplit(TSN_data);
        if (list0.Length != 4 || list0[0] != "L:3") { ok=false; break; }
        string [] list1;
        list1 = SecsPort.ListSplit(list0[1]);
        if (list1.Length < 1) { ok = false; break; }
        if (list1.Length == 2) { DATAID = list1[1];} else { DATAID = ""; }
        list1 = SecsPort.ListSplit(list0[2]);
        if (list1.Length < 1) { ok = false; break; }
        if (list1.Length == 2) { CEID = list1[1];} else { CEID = ""; }
        list1 = SecsPort.ListSplit(list0[3]);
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
                if (list4.Length != 3 || list4[0] != "L:2") { ok=false; break; }
                string [] list5;
                list5 = SecsPort.ListSplit(list4[1]);
                if (list5.Length < 1) { ok = false; break; }
                if (list5.Length == 2) { DVNAME = list5[1];} else { DVNAME = ""; }
                list5 = SecsPort.ListSplit(list4[2]);
                if (list5.Length < 1) { ok = false; break; }
                if (list5.Length == 2) { DVVAL = list5[1];} else { DVVAL = ""; }
                }
            if (!ok) break;
            }
        if (!ok) break;
        if (send_reply) {
            string reply; // TBD create reply
            sp.SendReply(6, 4, transID, reply);
            }
        return;
        } // end while(ok)
    } // end recv_S6F3
```
