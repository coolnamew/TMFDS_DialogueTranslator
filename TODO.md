# List of various bugs that need fixing
- [x] fix '#' symbol being written to file instead being ignored
- [ ] fix 'clearPrev = 1' being assigned to DialoguePart BEFORE the DialoguePart that actually contains the '#' symbol
- [x] fix 'raw' and 'processedRaw' using original text and not translated one
- [x] fix 'processedRaw' not removing '#' and '@' symbols
- [x] fix punctiation symbols being read as a part of next DialoguePart
- [X] fix '@' symbol sometimes being added at the end of the string
- [x] fix not reading the translated log name from the file
- [x] fix programm crashing if no Settings.json file was found
- [x] fix programm crashing if InputFolder is not set
- [x] fix programm crashing if InputFolder is not set and 'Input' button was pressed
- [x] fix programm crashing if OutputFolder is not set and 'Output' button was pressed
- [x] fix programm crashing if InputFolder is not set and 'Open file' button was pressed


# Features to add:
- [x] button that copies entire dialogue, and button that copies entire translated dialogue
- [x] dark mode