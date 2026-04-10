# S1F1R - Are You Online?

**Direction:** Sent by Host and Equipment

---

| **S1F1R** | Are You Online? | Sent by Host and Equipment |

Format:

_header only_

```
    // S1F1R C# Receive message - add next line to setup
    //sp is a SecsPort or SecsHost object reference
    sp.MessageTypeAdd( 1, 1, new SecsMsgReceiveDelegate(recv_S1F1R));

// receive method
void recv_S1F1R(object sender, int stream, int function, bool send_reply, int transID, string TSN_data, string header) {
    //SecsPort sp = (SecsPort)sender;
    //SecsHost sp = (SecsHost)sender;
    bool ok=true;
    while (ok) {   // break out of loop on error
        // no data expected
        if (send_reply) {
            string reply; // TBD create reply
            sp.SendReply(1, 2, transID, reply);
            }
        return;
        } // end while(ok)
    } // end recv_S1F1R
```

|     |     |     |
| --- | --- | --- |
