<!-- START doctoc generated TOC please keep comment here to allow auto update -->
<!-- DON'T EDIT THIS SECTION, INSTEAD RE-RUN doctoc TO UPDATE -->


- [Generating / Updating TOCs](#generating--updating-tocs)

<!-- END doctoc generated TOC please keep comment here to allow auto update -->

This page contains handy tools, utilities, tips and tricks, etc.

# Generating / Updating TOCs #

At the time of writing Github does not directly support TOC generation. An easy way to generate/update TOCs in wiki pages is to use [doctoc](https://github.com/thlorenz/doctoc).

**Steps**

1. Install npm (see section 'installing npm' on [this page](https://www.npmjs.com/))
1. Follow the instructions on [doctoc wiki](https://github.com/thlorenz/doctoc) to install doctoc
1. Update the TOC on all .md files, e.g. by running `doctoc /path/to/file/or/root/directory --notitle`. The `--notitle` flag is optional and removes unnecessary TOC header and link to doctoc.
