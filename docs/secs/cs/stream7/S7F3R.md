# S7F3R - Process Program Send

**Source:** [SECS-II Automated Code Generation Tool](http://hume.com/secs/msgsCS.html)

**Sent by:** Host and Equipment

## Format

{L:2
[PPID](http://hume.com/secs/items.html#PPID)

[PPBODY](http://hume.com/secs/items.html#PPBODY) }

## Details

Request to send a process program with its ID and body data.

## C# Code

```csharp
    // S7F3R C# Receive message - add next line to setup
    //sp is a SecsPort or SecsHost object reference
    sp.MessageTypeAdd( 7, 3, new SecsMsgReceiveDelegate(recv_S7F3R));

// receive method
void recv_S7F3R(object sender, int stream, int function, bool send_reply, int transID, string TSN_data, string header) {
    //SecsPort sp = (SecsPort)sender;
    //SecsHost sp = (SecsHost)sender;
    bool ok=true;
    while (ok) {   // break out of loop on error
        // expect L:2 PPID PPBODY
        // variables for data items and parsing
        string PPID;  	// A:80 (varies)  process program ID
        int [] PPBODY;  	// B:n (varies)  process program data, any non-list type
        string [] list0;
        list0 = SecsPort.ListSplit(TSN_data);
        if (list0.Length != 3 || list0[0] != "L:2") { ok=false; break; }
        string [] list1;
        list1 = SecsPort.ListSplit(list0[1]);
        if (list1.Length < 1) { ok = false; break; }
        if (list1.Length == 2) { PPID = list1[1];} else { PPID = ""; }
        list1 = SecsPort.ListSplit(list0[2]);
        if (list1.Length < 1) { ok = false; break; }
        PPBODY = new int[list1.Length-1];
        for(int i=0; i < PPBODY.Length; i++) {
            PPBODY[i] = sp.BinToInt(list1[1+i]);
            }
        if (send_reply) {
            string reply; // TBD create reply
            sp.SendReply(7, 4, transID, reply);
            }
        return;
        } // end while(ok)
    } // end recv_S7F3R
```
