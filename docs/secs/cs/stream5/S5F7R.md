# S5F7R - List Enabled Alarm Request

**Direction:** Sent by Host Only

---

Format:

_header only_

```csharp
    // S5F7R C# Receive message - add next line to setup
    //SecsPort sp=your_SecsPort;
    sp.MessageTypeAdd( 5, 7, new SecsMsgReceiveDelegate(recv_S5F7R));

// receive method
void recv_S5F7R(object sender, int stream, int function, bool send_reply, int transID, string TSN_data, string header) {
    SecsPort sp = (SecsPort)sender;
    bool ok=true;
    while (ok) {   // break out of loop on error
        // no data expected
        if (send_reply) {
            string reply; // TBD create reply
            sp.SendReply(5, 8, transID, reply);
            }
        return;
        } // end while(ok)
    // bad data
    sp.SendS9(7, header);
    } // end recv_S5F7R
```
