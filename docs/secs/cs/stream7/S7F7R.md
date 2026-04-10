# S7F7R - Process Program ID Request

**Source:** [SECS-II Automated Code Generation Tool](http://hume.com/secs/msgsCS.html)

**Sent by:** Equipment Only

## Format

[MID](http://hume.com/secs/items.html#MID)

## Details

Request sent by equipment to get the process program ID for a given material ID.

## C# Code

```csharp
    // S7F7R C# Receive message - add next line to setup
    //SecsHost sp=your_SecsHost;
    sp.MessageTypeAdd( 7, 7, new SecsMsgReceiveDelegate(recv_S7F7R));

// receive method
void recv_S7F7R(object sender, int stream, int function, bool send_reply, int transID, string TSN_data, string header) {
    SecsHost sp = (SecsHost)sender;
    bool ok=true;
    while (ok) {   // break out of loop on error
        // expect MID
        // variables for data items and parsing
        string MID;  	// A:16 (varies)  material ID, E40 restricts to A:n
        string [] list0;
        list0 = SecsPort.ListSplit(TSN_data);
        if (list0.Length < 1) { ok = false; break; }
        if (list0.Length == 2) { MID = list0[1];} else { MID = ""; }
        if (send_reply) {
            string reply; // TBD create reply
            sp.SendReply(7, 8, transID, reply);
            }
        return;
        } // end while(ok)
    } // end recv_S7F7R
```
