# **The information described here only applies to parse.com hosted app as push notification support for the open source Parse Server is NOT yet implemented in parse4cn1!**

Parse simplifies the process of configuring push notifications while giving app developers sufficient flexibility in creating an implementation that is customized to meet their app's requirements. However, it might be difficult to figure out where to start.  This page describes a reference push implementation. 

<!-- START doctoc generated TOC please keep comment here to allow auto update -->
<!-- DON'T EDIT THIS SECTION, INSTEAD RE-RUN doctoc TO UPDATE -->


- [Reference Push Flow Diagram](#reference-push-flow-diagram)
- [Reference Implementation](#reference-implementation)
  - [A note on 'secret' push messages](#a-note-on-secret-push-messages)

<!-- END doctoc generated TOC please keep comment here to allow auto update -->

# Reference Push Flow Diagram
The following flowchart abstracts from the different platforms and defines a reference flow for responding to incoming push messages. 

![parse4cn1 reference push flow](https://github.com/sidiabale/parse4cn1/wiki/res/Push-Notification-Reference-Flow.png)

> Note that the above flow is a 'happy flow', i.e., it does not include error handling. However, it's important that you also consider error situations.


# Reference Implementation
The reference flow described above is demonstrated by a reference implementation in the parse4cn1 test app available whose source code is available on [github](https://github.com/sidiabale/parse4cn1/tree/master/test/CN1TestApp). This implementation is already described in the push [setup guides][TODO: Link to setup guide in push overview doc] for the different platforms and will not be repeated here. Instead, the following table identifies platform-specific difference w.r.t. the steps outlined in the reference flow. 

> This information is based on experience gained during implementing push notifications in the parse4cn1 test app and thus maybe be incomplete and in some respects even incorrect. If you notice any errors, please file an [issue](https://github.com/sidiabale/parse4cn1/issues/new) so that this page can be updated.

## A note on 'secret' push messages
TODO: Document content-available on iOS and messages with no title/alert on Android; not possible on WP



