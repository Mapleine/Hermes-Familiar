// Risk.swift
// Port of src/Risk.cs + src/PythonRisk.cs, plus the Scan helpers they call from
// src/Diagnostics.cs (EventFilter, Diagnostics, TemporaryFile, TemporaryRemoval,
// Cleanup).
//
// This is a static estimate over the *display text* of an approval request. It
// never executes, expands or resolves anything: the file is pure text analysis.
// Ordering, dedup rules, level thresholds and summary composition follow the C#
// source exactly, because the lamp and the headline depend on which branch runs
// first. Strings are walked as UTF-16 code units, as C# does, so offsets, quote
// handling and `Length` limits line up with the original.

import Foundation

enum RiskLevel: Int {
    case low = 0
    case caution = 1
    case high = 2
}

struct RiskAssessment {
    let level: RiskLevel
    let levelText: String      // "LOW" / "CAUTION" / "HIGH"
    let reason: String         // Risk.Reason
    let summary: String        // Risk.Summary
    let lamp: UInt32           // 0xFF75EDB2 / 0xFFFFC456 / 0xFFFF6969
}

enum RiskAnalyzer {
    /// Risk.Assess. `description` and `surface` are host prose; the C# analyser
    /// accepts them and never reads them either.
    static func assess(_ command: String, _ description: String, _ surface: String) -> RiskAssessment {
        let scan = RiskScan()
        if command.allSatisfy({ $0.isWhitespace }) {
            scan.unknown()
        } else if command.utf16.count > 65536 {
            scan.warn("Long request", "The request exceeds the analysis limit. Inspect the full text.")
        } else {
            if RiskText.match(#"[\u202a-\u202e\u2066-\u2069]"#, command) {
                scan.alert("Hidden direction", "Direction controls may disguise the order of the command.")
            }
            if RiskText.match(#"(?i)\*{3,}|\bredacted\b"#, command) {
                scan.warn("Partial details", "Some values may be hidden.")
            }
            if RiskText.match(#"^\s*(?:from\s+\w+\s+import\s|import\s+\w+|(?:print|open|os\.remove|shutil\.rmtree|Path)\s*\()"#, command) {
                scan.script(command)
            } else {
                scan.read(command, 0)
            }
        }
        return scan.result()
    }
}

// MARK: - Character helpers

/// Code units used by the lexer. C# compares `char`, so everything is a UTF-16
/// code unit here too.
private enum RiskCU {
    static let dquote: UInt16 = 0x22       // "
    static let quote: UInt16 = 0x27        // '
    static let hash: UInt16 = 0x23         // #
    static let dollar: UInt16 = 0x24       // $
    static let amp: UInt16 = 0x26          // &
    static let lparen: UInt16 = 0x28       // (
    static let rparen: UInt16 = 0x29       // )
    static let colon: UInt16 = 0x3A        // :
    static let semi: UInt16 = 0x3B         // ;
    static let lt: UInt16 = 0x3C           // <
    static let gt: UInt16 = 0x3E           // >
    static let at: UInt16 = 0x40           // @
    static let backslash: UInt16 = 0x5C    // \
    static let backtick: UInt16 = 0x60     // `
    static let lbrace: UInt16 = 0x7B       // {
    static let pipe: UInt16 = 0x7C         // |
    static let rbrace: UInt16 = 0x7D       // }
    static let newline: UInt16 = 0x0A
    static let bang: UInt16 = 0x21         // !
    static let zero: UInt16 = 0x30
    static let nine: UInt16 = 0x39

    /// ";|&\n(){}" from Read().
    static let separators: Set<UInt16> = Set(Array(";|&\n(){}".utf16))
    /// "@~^%!" from Script().
    static let scriptMarkers: Set<UInt16> = Set(Array("@~^%!".utf16))
    /// "_:{}" from the variable-reference scan.
    static let referenceChars: Set<UInt16> = Set(Array("_:{}".utf16))
}

// MARK: - Text helpers

private enum RiskText {
    // MARK: regex cache

    /// Compiled-pattern cache. NSRegularExpression instances are immutable and
    /// safe to match from several threads; the lock only guards the dictionary.
    final class Cache: @unchecked Sendable {
        private let lock = NSLock()
        private var patterns: [String: NSRegularExpression] = [:]
        static let shared = Cache()

        func regex(_ pattern: String) -> NSRegularExpression? {
            lock.lock()
            defer { lock.unlock() }
            if let hit = patterns[pattern] { return hit }
            guard let made = try? NSRegularExpression(pattern: pattern, options: []) else { return nil }
            patterns[pattern] = made
            return made
        }
    }

    static func regex(_ pattern: String) -> NSRegularExpression? { Cache.shared.regex(pattern) }

    /// Regex.IsMatch: unanchored search.
    static func match(_ pattern: String, _ text: String) -> Bool {
        firstMatch(pattern, text) != nil
    }

    static func firstMatch(_ pattern: String, _ text: String) -> NSTextCheckingResult? {
        guard let re = regex(pattern) else { return nil }
        return re.firstMatch(in: text, options: [], range: NSRange(text.startIndex..., in: text))
    }

    static func matches(_ pattern: String, _ text: String) -> [NSTextCheckingResult] {
        guard let re = regex(pattern) else { return [] }
        return re.matches(in: text, options: [], range: NSRange(text.startIndex..., in: text))
    }

    /// Regex.Replace with a constant replacement (no `$` handling needed here:
    /// every template used by the analyser is a single safe character).
    static func replaceAll(_ pattern: String, _ text: String, _ template: String) -> String {
        guard let re = regex(pattern) else { return text }
        return re.stringByReplacingMatches(
            in: text, options: [], range: NSRange(text.startIndex..., in: text), withTemplate: template)
    }

    /// Regex.Replace with a MatchEvaluator. The result is inserted verbatim.
    static func transform(_ pattern: String, _ text: String,
                          _ body: (NSTextCheckingResult, NSString) -> String) -> String {
        let found = matches(pattern, text)
        if found.isEmpty { return text }
        let ns = text as NSString
        var out = ""
        out.reserveCapacity(ns.length)
        var cursor = 0
        for m in found {
            if m.range.location > cursor {
                out += ns.substring(with: NSRange(location: cursor, length: m.range.location - cursor))
            }
            out += body(m, ns)
            cursor = m.range.location + m.range.length
        }
        if cursor < ns.length {
            out += ns.substring(with: NSRange(location: cursor, length: ns.length - cursor))
        }
        return out
    }

    // MARK: scalars

    static func char(_ c: UInt16) -> String { String(decoding: [c], as: UTF16.self) }

    static func slice(_ chars: [UInt16], _ start: Int, _ end: Int) -> String {
        if start >= end { return "" }
        return String(decoding: chars[start..<end], as: UTF16.self)
    }

    /// Char.IsDigit (Unicode Nd).
    static func isDigit(_ c: UInt16) -> Bool {
        if c >= RiskCU.zero && c <= RiskCU.nine { return true }
        guard let scalar = Unicode.Scalar(c) else { return false }
        return scalar.properties.generalCategory == .decimalNumber
    }

    /// Char.IsLetterOrDigit.
    static func isLetterOrDigit(_ c: UInt16) -> Bool {
        if c >= RiskCU.zero && c <= RiskCU.nine { return true }
        guard let scalar = Unicode.Scalar(c) else { return false }
        if scalar.properties.isAlphabetic { return true }
        return scalar.properties.generalCategory == .decimalNumber
    }

    /// Char.IsWhiteSpace.
    static func isWhiteSpace(_ c: UInt16) -> Bool {
        guard let scalar = Unicode.Scalar(c) else { return false }
        return scalar.properties.isWhitespace
    }

    /// String.TrimEnd() with no arguments.
    static func trimEnd(_ s: String) -> String {
        var scalars = Array(s.unicodeScalars)
        while let last = scalars.last, last.properties.isWhitespace { scalars.removeLast() }
        return String(String.UnicodeScalarView(scalars))
    }

    /// String.Trim() with no arguments.
    static func trim(_ s: String) -> String {
        var scalars = Array(s.unicodeScalars)
        while let first = scalars.first, first.properties.isWhitespace { scalars.removeFirst() }
        while let last = scalars.last, last.properties.isWhitespace { scalars.removeLast() }
        return String(String.UnicodeScalarView(scalars))
    }

    /// TrimEnd('\r').
    static func trimEndCarriageReturns(_ s: String) -> String {
        var out = s
        while out.hasSuffix("\r") { out.removeLast() }
        return out
    }

    // MARK: catalogue predicates

    /// Scan.Is: a whole word from a space-separated name list.
    static func isWord(_ word: String, _ names: String) -> Bool {
        if word.isEmpty || word.contains(" ") { return false }
        return (" " + names + " ").contains(" " + word + " ")
    }

    /// Scan.Sensitive.
    static func sensitive(_ path: String) -> Bool {
        match(#"(?:^|[/\\:=@])(?:\.env(?:\.[\w-]+)?|\.ssh|\.aws|\.netrc|\.npmrc|id_rsa|id_ed25519|credentials(?:\.json)?|shadow|secrets?\.(?:json|txt|ya?ml)|[^/\\]*\.(?:pem|pfx|key))($|[/\\])"#,
              path)
    }
}

// MARK: - Scan

private final class RiskScan {
    private var high: [String] = []
    private var caution: [String] = []
    private var reads: [String] = []
    private var headline: String?
    private var inspection: String?
    private var stages = 0

    // MARK: findings

    func inspect(_ title: String, _ effect: String) {
        if inspection == nil { inspection = title }
        if !reads.contains(effect) { reads.append(effect) }
    }

    func alert(_ title: String, _ effect: String) {
        if high.isEmpty { headline = title }
        if !high.contains(effect) { high.append(effect) }
    }

    func warn(_ title: String, _ effect: String) {
        if headline == nil { headline = title }
        if !caution.contains(effect) { caution.append(effect) }
    }

    func unknown() {
        warn("Check full action", "Some behavior cannot be inferred from the displayed command.")
    }

    func result() -> RiskAssessment {
        if stages == 0 && headline == nil && inspection == nil { unknown() }
        let rank = high.isEmpty ? (caution.isEmpty ? 0 : 1) : 2
        if rank == 0 {
            return RiskAssessment(
                level: .low,
                levelText: "LOW",
                reason: inspection ?? "Looks read-only",
                summary: reads.isEmpty
                    ? "Recognized inspection or display operations. No changes detected."
                    : reads.joined(separator: " "),
                lamp: 0xFF75EDB2)
        }
        var all = high
        all.append(contentsOf: caution)
        all.append(contentsOf: reads)
        return RiskAssessment(
            level: rank == 2 ? .high : .caution,
            levelText: rank == 2 ? "HIGH" : "CAUTION",
            reason: headline ?? "",
            summary: all.joined(separator: " "),
            lamp: rank == 2 ? 0xFFFF6969 : 0xFFFFC456)
    }

    // MARK: helpers ported from Diagnostics.cs

    /// Scan.EventFilter. `at` sits on '@'; on success it moves to the closing '}'.
    private func eventFilter(_ chars: [UInt16], _ at: inout Int) -> Bool {
        var close = at
        while close < chars.count && chars[close] != RiskCU.rbrace { close += 1 }
        if close >= chars.count { return false }
        if close - at > 512 { return false }
        var body = RiskText.trimEnd(RiskText.slice(chars, at + 2, close))
        while body.hasSuffix(";") { body.removeLast() }
        let pairs = body.components(separatedBy: ";")
        for pair in pairs {
            if !RiskText.match(#"(?i)^\s*(logname|providername|id|level)\s*=\s*('[\w ./-]+'|"[\w ./-]+"|\d+(?:,\s*\d+)*)\s*$"#,
                               pair) { return false }
        }
        at = close
        return true
    }

    /// Scan.SimpleFilter. `at` sits on '{'; on success it moves to the closing '}'.
    private func simpleFilter(_ chars: [UInt16], _ at: inout Int) -> Bool {
        var close = at
        while close < chars.count && chars[close] != RiskCU.rbrace { close += 1 }
        if close >= chars.count { return false }
        if close - at > 512 { return false }
        let test = RiskText.slice(chars, at + 1, close)
        if !RiskText.match(#"(?i)^\s*(?:-not\s+)?\$_(?:\.\w+)+(?:\s+-(?:eq|ne|gt|lt|ge|le|like|match)\s+(?:\d+|\$(?:null|true|false)|'[^']*'|"[^"$\x60]*"))?\s*$"#,
                           test) { return false }
        at = close
        return true
    }

    private func diagnostics(_ name: String, _ raw: [String], _ args: [String]) {
        if args.contains(where: { RiskText.sensitive($0) }) {
            alert("Sensitive read", "The query refers to a potentially sensitive file.")
        }
        if args.contains(where: { $0.contains("$") || $0.contains("`") || ($0.hasPrefix("@") && $0 != "@filter") }) {
            warn("Dynamic query", "A variable or expression determines part of this query.")
        }
        if args.contains(where: {
            RiskText.match(#"^-(computer|cim|session|cred|asjob|namespace|inputobject|resourceuri|outvariable|pipelinevariable)|^[/\\]{2}"#, $0)
        }) {
            warn("Query scope", "Check the session, target computer and credentials used for this query.")
        }
        if name.hasPrefix("get-") || RiskText.isWord(name, "gcim gwmi") {
            let allowed = name == "get-winevent"
                ? "-logname -maxevents -oldest -filterhashtable -listlog -listprovider -providername"
                : name.hasPrefix("get-net")
                    ? "-localport -remoteport -state -localaddress -remoteaddress -owningprocess -enabled -direction -action -displayname -name"
                    : "-classname -class -property -filter -keyonly"
            if args.contains(where: { $0.hasPrefix("-") && !RiskText.isWord($0, allowed + " -erroraction -ea") }) {
                warn("Query options", "Check additional diagnostic options and where the query runs.")
            }
        }
        if name == "nvidia-smi" {
            if raw.contains(where: {
                !RiskText.match(#"^(?:-q|-L|--list-gpus|--query|--query-(?:gpu|compute-apps|accounted-apps)=[\w.,%-]+|--format=csv(?:,noheader|,nounits)*|--id=[\w:.-]+)$"#, $0)
            }) {
                warn("GPU options", "Check the GPU options. Some modes change device settings or write a report.")
            } else {
                inspect("GPU query", "Lists graphics devices or reads GPU usage and memory statistics.")
            }
        } else if name == "netstat" || name.hasPrefix("get-net") {
            if name == "netstat" && args.contains(where: { !RiskText.match(#"^(?:-[abefnopqrstux]+|tcp6?|udp6?)$"#, $0) }) {
                warn("Network options", "Check the network diagnostic options and target.")
            } else {
                inspect("Network status", "Lists local connections, listening ports or firewall rules.")
            }
        } else if name == "get-winevent" {
            if args.contains("-path") || args.contains("-filterxml") {
                warn("Event source", "Check the supplied event archive or XML query.")
            } else {
                inspect("Event log query", "Reads Windows event records. Output may include account names or addresses.")
            }
        } else if args.contains(where: {
            RiskText.match(#"^win32_(?:processor|videocontroller|computersystem|operatingsystem|physicalmemory|logicaldisk|diskdrive|baseboard|bios|networkadapter|computersystemproduct)$"#, $0)
        }) {
            inspect("Hardware query", "Reads Windows hardware or operating system information through CIM.")
        } else {
            warn("CIM query", "Check the requested management class, provider and data returned.")
        }
    }

    /// Scan.TemporaryFile: only literal disposable files.
    private func temporaryFile(_ path: String) -> Bool {
        let p = path.lowercased().replacingOccurrences(of: "\\", with: "/")
        if p.utf16.count > 512 || p.contains("..") || p.contains("//") || RiskText.sensitive(p) { return false }
        return RiskText.match(#"^(?:/tmp/|/var/tmp/|\$env:temp/|%temp%/|[a-z]:/users/[\w.-]+/appdata/local/temp/)[\w.-]+\.(?:tmp|chunk|part)(?:[.-]?\d+)?$"#, p)
    }

    private func temporaryRemoval(_ args: [String]) -> Bool {
        let targets = args.filter { !RiskText.isWord($0, "-literalpath -path -force -f --") }
        return !targets.isEmpty && targets.allSatisfy { temporaryFile($0) }
    }

    private func cleanup() {
        warn("Temp cleanup", "Deletes named temporary files. Check that no unfinished transfer still needs them.")
    }

    // MARK: Read

    /// Scan.Read: the shell lexer. Quoted operators and search terms stay intact;
    /// it re-enters only for a command substitution or an explicit interpreter
    /// command argument.
    func read(_ input: String, _ depth: Int) {
        if depth > 6 || stages > 512 { unknown(); return }
        if input.contains("<<") && pythonBlock(input, depth) { return }

        let chars = Array(input.utf16)
        var words: [String] = []
        var word: [UInt16] = []
        var quote: UInt16 = 0
        var piped = false
        var started = false
        var redirect = ""

        func flush() {
            if !started { return }
            let arg = String(decoding: word, as: UTF16.self)
            if redirect.isEmpty {
                words.append(arg)
            } else {
                let dest = arg.lowercased()
                if RiskText.sensitive(dest) {
                    alert("Sensitive file", "A redirection accesses a potentially sensitive file.")
                }
                if redirect != "<" && !RiskText.isWord(dest, "/dev/null nul $null &1 &2") {
                    warn("File output", redirect == ">>" ? "Appends output to a file." : "Writes output and may replace an existing file.")
                }
                redirect = ""
            }
            word.removeAll()
            started = false
        }

        var i = 0
        while i < chars.count {
            let c = chars[i]
            let next: UInt16 = (i + 1 < chars.count) ? chars[i + 1] : 0

            // Command substitution: analysed as its own command, never expanded.
            if quote != RiskCU.quote && c == RiskCU.dollar && next == RiskCU.lparen {
                let start = i + 2
                var nest = 1
                var q: UInt16 = 0
                var j = start
                while j < chars.count {
                    let ch = chars[j]
                    if q != 0 {
                        if ch == q { q = 0 }
                    } else if ch == RiskCU.quote || ch == RiskCU.dquote {
                        q = ch
                    } else if ch == RiskCU.lparen {
                        nest += 1
                    } else if ch == RiskCU.rparen {
                        nest -= 1
                        if nest == 0 { break }
                    }
                    j += 1
                }
                if nest != 0 { unknown() }
                read(RiskText.slice(chars, start, j), depth + 1)
                word.append(contentsOf: Array("$()".utf16))
                started = true
                i = j + 1
                continue
            }

            // A backslash only escapes a quote or a newline.
            if quote != RiskCU.quote && c == RiskCU.backslash
                && (next == RiskCU.dquote || next == RiskCU.quote || next == RiskCU.newline) {
                if next != RiskCU.newline {
                    word.append(next)
                    started = true
                }
                i += 2
                continue
            }

            // A backtick is unexplained, but the character is still lexed as text.
            if quote != RiskCU.quote && c == RiskCU.backtick { unknown() }

            if quote != RiskCU.quote && c == RiskCU.dollar && next != RiskCU.lparen {
                var end = i + 1
                while end < chars.count
                    && (RiskText.isLetterOrDigit(chars[end]) || RiskCU.referenceChars.contains(chars[end])) {
                    end += 1
                }
                let reference = RiskText.slice(chars, i + 1, end).lowercased()
                if RiskText.match("token|password|secret|api_key", reference) {
                    alert("Sensitive value", "May use a credential from a variable.")
                }
            }

            if quote != 0 {
                if c == quote { quote = 0 } else { word.append(c) }
            } else if c == RiskCU.dquote || c == RiskCU.quote {
                quote = c
                started = true
            } else if c == RiskCU.hash && !started {
                while i + 1 < chars.count && chars[i + 1] != RiskCU.newline { i += 1 }
            } else if c == RiskCU.gt || c == RiskCU.lt {
                if word.count == 1 && RiskText.isDigit(word[0]) {
                    started = false
                    word.removeAll()
                }
                flush()
                if !redirect.isEmpty { unknown() }
                redirect = RiskText.char(c)
                if next == c {
                    redirect += RiskText.char(c)
                    i += 1
                    if c == RiskCU.lt { unknown() }
                } else if next == RiskCU.amp {
                    word.append(next)
                    started = true
                    i += 1
                }
            } else if c == RiskCU.at && next == RiskCU.lbrace && !started && words.count == 2
                && words[0].lowercased() == "get-winevent"
                && words[1].lowercased() == "-filterhashtable"
                && eventFilter(chars, &i) {
                words.append("@filter")
            } else if c == RiskCU.lbrace && words.count == 1 && !started
                && RiskText.isWord(words[0].lowercased(), "where-object ?")
                && simpleFilter(chars, &i) {
                // The entire block was a property comparison, with no subcommands.
            } else if RiskCU.separators.contains(c) {
                flush()
                if !words.isEmpty {
                    stage(words, piped, depth)
                    words.removeAll()
                    if stages > 512 { unknown(); return }
                }
                if !redirect.isEmpty { unknown(); redirect = "" }
                if c == RiskCU.lparen || c == RiskCU.lbrace { unknown() }
                piped = c == RiskCU.pipe && next != RiskCU.pipe
                if (c == RiskCU.amp || c == RiskCU.pipe) && next == c { i += 1 }
            } else if RiskText.isWhiteSpace(c) {
                flush()
            } else {
                started = true
                word.append(c)
            }
            i += 1
        }

        flush()
        let tail = RiskText.trimEnd(input)
        if quote != 0 || !redirect.isEmpty || (piped && words.isEmpty)
            || tail.hasSuffix("&&") || tail.hasSuffix("||") {
            unknown()
        }
        if !words.isEmpty { stage(words, piped, depth) }
    }

    // MARK: Stage

    private func stage(_ words: [String], _ piped: Bool, _ depth: Int) {
        stages += 1
        var at = 0
        while at < words.count && RiskText.match(#"^[a-zA-Z_]\w*="#, words[at]) { at += 1 }
        if at == words.count { unknown(); return }
        var name = words[at].lowercased()
        // Math.Max(name.LastIndexOf('/'), name.LastIndexOf('\\')), on code units.
        let units = Array(name.utf16)
        var cut = -1
        for (k, unit) in units.enumerated() where unit == 0x2F || unit == 0x5C { cut = k }
        if cut >= 0 {
            name = String(decoding: units[(cut + 1)...], as: UTF16.self)
            unknown()
        }
        if name.hasSuffix(".exe") { name = String(name.dropLast(4)) }
        let raw = Array(words[(at + 1)...])
        let args = raw.map { $0.lowercased() }
        let sub = args.isEmpty ? "" : args[0]

        if args.count == 1 && RiskText.isWord(sub, "--help --version")
            && RiskText.isWord(name, "rm rmdir unlink shred truncate git curl wget chmod chown grep rg find cat head tail") {
            return
        }

        if RiskText.isWord(name, "get-ciminstance get-wmiobject gcim gwmi get-winevent nvidia-smi netstat get-nettcpconnection get-netudpendpoint get-netfirewallrule") {
            diagnostics(name, raw, args)
            return
        }

        if RiskText.isWord(name, "sh bash zsh pwsh powershell cmd") {
            if piped { alert("Runs input", "Feeds command output into a shell for execution.") }
            if RiskText.isWord(name, "pwsh powershell")
                && args.contains(where: { RiskText.isWord($0, "-enc -encodedcommand -e") }) {
                alert("Encoded script", "Runs encoded instructions that are difficult to inspect.")
            }
            let i = args.firstIndex(where: { RiskText.isWord($0, "-c -lc -command /c /k") }) ?? -1
            if i >= 0 && i + 1 < raw.count {
                if RiskText.isWord(name, "pwsh powershell")
                    && args[0..<i].contains(where: { !RiskText.isWord($0, "-noprofile -noninteractive -nologo") }) {
                    warn("Shell options", "Additional PowerShell startup options need review.")
                }
                if RiskText.isWord(name, "bash sh zsh") {
                    read(raw[i + 1], depth + 1)
                } else {
                    read(raw[(i + 1)...].joined(separator: " "), depth + 1)
                }
            } else {
                warn("Shell input", "The shell's full instructions are unavailable or use an unsupported form.")
            }
            return
        }

        if RiskText.isWord(name, "sudo runas doas")
            || (name == "start-process" && args.contains("runas")) {
            alert("Elevated access", "Requests a different account or elevated privileges.")
            if name == "sudo" && !raw.isEmpty && !sub.hasPrefix("-") && depth < 6 {
                stage(raw, false, depth + 1)
            }
            return
        }

        if RiskText.isWord(name, "iex invoke-expression eval") {
            alert("Runs input", "Interprets supplied text as executable code.")
            return
        }

        if name == "find" && (args.contains("-exec") || args.contains("-execdir")) {
            let i = args.firstIndex(where: { $0 == "-exec" || $0 == "-execdir" }) ?? -1
            warn("Find action", "Runs a command on matching paths.")
            if i + 1 < raw.count && depth < 6 {
                stage(Array(raw[(i + 1)...]), false, depth + 1)
            }
            if !args.contains("-delete") { return }
        }

        if RiskText.isWord(name, "rm rmdir rd del erase unlink remove-item ri shred truncate clear-content remove-itemproperty mkfs diskpart format format-volume clear-disk wipe rmtree delete destroy")
            || (name == "find" && args.contains("-delete")) {
            if RiskText.isWord(name, "remove-item ri clear-content remove-itemproperty format-volume clear-disk")
                && args.contains("-whatif") {
                warn("Deletion preview", "Requests a preview of a removal. Check the selected targets.")
            } else if RiskText.isWord(name, "mkfs format format-volume clear-disk diskpart") {
                alert("Disk changes", "Can change disk layout or erase a volume.")
            } else if !piped && RiskText.isWord(name, "rm unlink remove-item ri del") && temporaryRemoval(args) {
                cleanup()
            } else {
                let recursive = args.contains {
                    $0 == "-recurse" || $0 == "--recursive" || RiskText.match(#"^-[a-z]*r[a-z]*$"#, $0)
                }
                alert("Data loss", recursive
                    ? "Removes files and subfolders recursively."
                    : "May delete or clear the selected data.")
            }
            return
        }

        if RiskText.isWord(name, "chmod chown icacls regedit set-acl set-executionpolicy set-mppreference disable-netfirewallrule")
            || (name == "reg" && RiskText.isWord(sub, "add delete import restore"))
            || (name == "schtasks" && sub != "/query") {
            alert("System changes", "Can change permissions, system settings or scheduled tasks.")
            return
        }

        if name == "git" {
            if !raw.isEmpty && raw[0] == "-c" { unknown() }
            git(args)
            if RiskText.isWord(sub, "status diff log ls-files show") {
                inspect("Git inspection", "Displays repository status, file differences or history.")
            }
            return
        }

        if RiskText.isWord(name, "echo write-output write-host printf") {
            inspect("Display text", "Displays supplied text or values.")
            return
        }

        if RiskText.isWord(name, "curl wget invoke-webrequest invoke-restmethod iwr irm ssh scp sftp upload") {
            let sends = RiskText.isWord(name, "scp sftp upload")
                || raw.contains(where: {
                    RiskText.isWord($0, "-T -F -d")
                        || (name == "curl" && ($0.hasPrefix("-T") || $0.hasPrefix("-F") || $0.hasPrefix("-d")))
                })
                || args.contains(where: {
                    RiskText.match(#"^--(upload-file|form|data(?:-\w+)?)(=|$)"#, $0) || RiskText.isWord($0, "-infile -body")
                })
            if sends {
                alert("Data transfer", "May send local data to a remote destination.")
            } else if name == "curl" && raw.contains(where: { RiskText.isWord($0, "--range -r --parallel -Z") }) {
                warn("Range download", "Requests remote data in ranges or parallel transfers. Check the source and partial files.")
            } else if args.contains(where: { $0.hasPrefix("https://") && ($0.hasSuffix(".json") || $0.contains("/api/")) }) {
                warn("Remote metadata", "Requests metadata from a remote service. Check the destination and response.")
            } else {
                warn("Network request", "Contacts a remote service.")
            }
            if name == "curl" && raw.contains(where: { $0.hasPrefix("--config") || $0.hasPrefix("-K") }) {
                warn("Network options", "A curl configuration file can supply additional options.")
            }
            if args.contains(where: {
                (!$0.contains("://") && RiskText.sensitive($0))
                    || $0.hasPrefix("authorization:")
                    || RiskText.isWord($0, "-u --user -credential")
            }) {
                alert("Sensitive access", "May use credentials or a sensitive file in the request.")
            }
            if raw.contains(where: { RiskText.isWord($0, "-o -O --output --remote-name") || $0.hasPrefix("--output=") })
                || args.contains("-outfile") {
                warn("File output", "Saves the response to disk.")
            }
            return
        }

        if RiskText.isWord(name, "python python3 py node") {
            let i = raw.firstIndex(where: { $0 == "-c" || (name == "node" && $0 == "-e") }) ?? -1
            if i >= 0 && i + 1 < raw.count {
                if name == "node" || piped || i + 2 != raw.count
                    || raw[0..<i].contains(where: { !RiskText.isWord($0, "-I -B -S -E -u -3") }) {
                    warn("Script context", "Check the interpreter, startup options and additional input.")
                }
                script(raw[i + 1])
                return
            }
            if piped { alert("Runs input", "Feeds command output into an interpreter.") }
            if raw.count != 1 || !RiskText.isWord(raw[0], "--version -V --help") {
                warn("External script", "The script or module contents are not visible in this request.")
            }
            return
        }

        if RiskText.isWord(name, "npm pip pip3 yarn pnpm dotnet")
            && (RiskText.isWord(sub, "--version -v --help")
                || (RiskText.isWord(name, "pip pip3 npm") && RiskText.isWord(sub, "list freeze show ls"))) {
            return
        }

        if RiskText.isWord(name, "npm pip pip3 yarn pnpm dotnet")
            && RiskText.isWord(sub, "install add ci publish restore update uninstall") {
            warn("Package changes", "May contact a registry and change packages or run setup code.")
            return
        }

        if RiskText.isWord(name, "set-content add-content out-file tee tee-object mkdir md new-item cp copy copy-item mv move move-item rename-item touch export-csv") {
            if args.contains(where: { RiskText.sensitive($0) }) {
                alert("Sensitive file", "May read or change a sensitive file.")
            } else {
                warn("File changes", "Creates, moves or writes local data.")
            }
            return
        }

        if RiskText.isWord(name, "rg grep findstr select-string sls") {
            inspect("Text search", "Searches text for the specified pattern.")
            if args.contains("--pre") || args.contains(where: { $0.hasPrefix("--pre=") }) { unknown() }
            if name == "rg" && args.contains("--files") { return }
            var pattern = args.contains {
                RiskText.isWord($0, "-e --regexp -pattern -f --file") || $0.hasPrefix("--regexp=")
            }
            var i = 0
            while i < args.count {
                if RiskText.isWord(args[i], "-e --regexp -pattern -g --glob -t --type -encoding -context -m --max-count") {
                    i += 2
                    continue
                }
                if args[i].hasPrefix("-") { i += 1; continue }
                if !pattern { pattern = true; i += 1; continue }
                if RiskText.sensitive(args[i]) {
                    alert("Sensitive file", "Searches a potentially sensitive file.")
                }
                i += 1
            }
            return
        }

        if RiskText.isWord(name, "cat type get-content gc head tail more less get-filehash get-clipboard") {
            if args.contains(where: { RiskText.sensitive($0) }) || name == "get-clipboard" {
                alert("Sensitive read", "May expose private file or clipboard contents.")
            } else if args.contains(where: { $0.hasPrefix("\\") || $0.hasPrefix("//") }) {
                warn("Network path", "May read from a network share.")
            } else {
                inspect("Local read", name == "get-filehash" ? "Calculates a file digest." : "Reads local file contents.")
            }
            return
        }

        if RiskText.isWord(name, "set-item set-itemproperty new-itemproperty remove-itemproperty")
            && args.contains(where: { RiskText.match(#"^(?:hk(?:cu|lm|cr|u|cc):|registry::|hkey_)"#, $0) }) {
            alert("Registry change", "May change Windows registry settings.")
            return
        }

        if RiskText.isWord(name, "pwd get-location where-object ? whoami ls dir gci get-childitem get-item test-path resolve-path get-command get-help get-date get-process get-service get-host hostname uname which where wc sort-object group-object measure-object select select-object format-table format-list ft fl out-string out-null convertto-json convertfrom-json") {
            if args.contains(where: { $0.hasPrefix("\\") || $0.hasPrefix("//") }) {
                warn("Network path", "May access a network share.")
            }
            return
        }

        if name == "find" && !args.contains(where: { RiskText.match(#"^-(exec|ok|fprint|fls)"#, $0) }) { return }

        if RiskText.match(#"(?:^|\.)(?:rmtree|remove|unlink|delete|removeat|rmdir|truncate)$"#, name)
            || (name == "drop" && RiskText.isWord(sub, "table database schema")) {
            alert("Data loss", "Can remove stored data.")
        } else {
            unknown()
        }
    }

    // MARK: Git

    private func git(_ a: [String]) {
        var i = 0
        while i < a.count && RiskText.isWord(a[i], "-c --no-pager --git-dir --work-tree") {
            i += a[i] == "--no-pager" ? 1 : 2
        }
        if i >= a.count { unknown(); return }
        let verb = a[i]
        i += 1
        let stop = i < a.count ? (a[i...].firstIndex(of: "--") ?? -1) : -1
        let flags = stop < 0 ? Array(a[i...]) : Array(a[i..<stop])
        let preview = flags.contains("--dry-run") || flags.contains("-n")

        if verb == "branch"
            && (flags.isEmpty || flags.contains("--list") || flags.contains("--show-current"))
            && !flags.contains(where: { RiskText.isWord($0, "-d -m -c --delete --move --copy") }) {
            return
        }
        if verb == "rm" && preview { return }
        if (verb == "rm" && flags.contains("--cached"))
            || (verb == "restore" && flags.contains("--staged")
                && !flags.contains("--worktree") && !flags.contains("-w")) {
            warn("Git index", "Changes staged files in the Git index.")
        } else if verb == "show" && flags.contains(where: { RiskText.sensitive($0) }) {
            alert("Sensitive read", "May display sensitive file contents from Git.")
        } else if verb == "clean" {
            if preview || flags.contains(where: { RiskText.match(#"^-[dfixqn]*n[dfixqn]*$"#, $0) }) { return }
            alert("Git clean", "Can delete untracked files from the working tree.")
        } else if (verb == "reset" && flags.contains("--hard")) || verb == "restore" || verb == "rm" {
            alert("Git changes", "May discard local work or remove tracked files.")
        } else if verb == "push" && !preview
            && flags.contains(where: {
                $0.hasPrefix("--force") || $0.hasPrefix("+") || RiskText.isWord($0, "-f --delete -d --mirror")
            }) {
            alert("Remote history", "Can overwrite or remove remote Git references.")
        } else if RiskText.isWord(verb, "push fetch pull clone ls-remote") {
            warn("Remote Git", verb == "push" && !preview ? "Publishes commits to a remote." : "Contacts a Git remote.")
        } else if flags.contains(where: { $0 == "--output" || $0.hasPrefix("--output=") }) {
            warn("File output", "Git can write its output to a file.")
        } else if flags.contains("--ext-diff") || flags.contains("--exec") {
            unknown()
        } else if !RiskText.isWord(verb, "status diff log show rev-parse ls-files ls-tree grep blame version --version help --help") {
            warn("Git operation", "Check the effects on the repository.")
        }
    }

    // MARK: Python

    /// Scan.PythonBlock: only a whole quoted here-document is literal. Following
    /// shell commands are scanned separately, including those after the marker.
    private func pythonBlock(_ input: String, _ depth: Int) -> Bool {
        guard let head = RiskText.firstMatch(
            #"^\s*(?:python3?|py)\s+(?:-\s+)?<<\s*(['"])([A-Za-z_]\w*)\1[ \t]*\r?\n"#, input) else { return false }
        let ns = input as NSString
        let marker = ns.substring(with: head.range(at: 2))
        let bodyStart = head.range.length
        var start = bodyStart
        while start < ns.length {
            var end = ns.range(of: "\n", options: [],
                               range: NSRange(location: start, length: ns.length - start)).location
            if end == NSNotFound { end = ns.length }
            let line = RiskText.trimEndCarriageReturns(ns.substring(with: NSRange(location: start, length: end - start)))
            if line == marker {
                script(ns.substring(with: NSRange(location: bodyStart, length: start - bodyStart)))
                if end < ns.length - 1 { read(ns.substring(from: end + 1), depth + 1) }
                return true
            }
            start = end + 1
        }
        warn("Partial script", "The Python block has no closing marker.")
        script(ns.substring(from: bodyStart))
        return true
    }

    /// Scan.Script: extract literals before looking for calls. Markers are never
    /// accepted from the source, and unsupported syntax cannot qualify for LOW.
    func script(_ source: String) {
        let previous = caution.count + high.count
        let chars = Array(source.utf16)
        var code: [UInt16] = []
        var literals: [String] = []
        var simple = true

        var i = 0
        while i < chars.count {
            var c = chars[i]
            if c == RiskCU.hash {
                while i + 1 < chars.count && chars[i + 1] != RiskCU.newline { i += 1 }
            } else if c == RiskCU.quote || c == RiskCU.dquote {
                i += 1
                let start = i
                while i < chars.count && chars[i] != c {
                    if chars[i] == RiskCU.backslash { i += 1 }
                    i += 1
                }
                if i >= chars.count {
                    simple = false
                    break
                }
                let value = RiskText.slice(chars, start, i)
                if value.contains("\n") || value.contains("\r") { simple = false }
                code.append(RiskCU.at)
                code.append(contentsOf: String(literals.count).utf16)
                code.append(RiskCU.colon)
                literals.append(value)
            } else {
                if RiskCU.scriptMarkers.contains(c) {
                    simple = false
                    c = RiskCU.bang
                }
                code.append(c)
            }
            i += 1
        }

        let calls = String(decoding: code, as: UTF16.self)

        if RiskText.match(#"\b(?:eval|exec|__import__|os\.(?:system|popen)|subprocess\.(?:run|call|Popen|check_output|check_call))\s*\("#, calls) {
            alert("Runs code", "The script can run other code or commands.")
        }
        if RiskText.match(#"\b(?:os\.environ|os\.getenv|from\s+os\s+import\s+(?:environ|getenv))\b"#, calls) {
            warn("Environment read", "Environment variables can contain credentials or private configuration.")
        }
        if RiskText.match(#"\b(?:open|Path|read_text|read_bytes)\s*\("#, calls)
            && literals.contains(where: { RiskText.sensitive($0.lowercased()) }) {
            alert("Sensitive read", "Python refers to a potentially sensitive file.")
        }
        if RiskText.match(#"\.(?:write_text|write_bytes)\s*\("#, calls)
            && literals.contains(where: { $0.lowercased().hasSuffix(".py") }) {
            warn("Script changes", "Rewrites Python scripts and can replace earlier logic. Review the edits before the next run.")
            if literals.contains(where: { RiskText.match(#"\bcurl\b.*(?:-C\s+-|--continue-at)"#, $0) }) {
                warn("Download edits", "The replacement text includes curl resume options. Check how partial downloads are handled.")
            }
        } else if RiskText.match(#"\.(?:write_text|write_bytes|writeFile|writeFileSync|write|writelines)\s*\("#, calls) {
            warn("File changes", "The script writes data and may replace existing files or scripts.")
        }

        for m in RiskText.matches(#"\bopen\s*\([^()\n]*?,\s*(?:mode\s*=\s*)?@(\d+):"#, calls) {
            let idText = (calls as NSString).substring(with: m.range(at: 1))
            guard let id = Int(idText), id >= 0, id < literals.count else { continue }
            let mode = literals[id]
            if mode.contains("a") {
                warn("File append", "Adds bytes to an existing file or creates it if missing.")
            } else if mode.contains("w") || mode.contains("x") || mode.contains("+") {
                warn("File changes", "Opens a file for writing and may truncate existing contents.")
            }
        }

        // Remove only the exact, bounded cleanup calls from the loss scan. A
        // second unresolved deletion must still override this finding.
        let rest = RiskText.transform(
            #"\b(?:os\.(?:unlink|remove)\(\s*@(\d+):\s*\)|Path\(\s*@(\d+):\s*\)\.unlink\(\s*\))"#,
            calls
        ) { m, ns in
            let first = m.range(at: 1)
            let second = m.range(at: 2)
            let idText = first.location != NSNotFound
                ? ns.substring(with: first)
                : (second.location != NSNotFound ? ns.substring(with: second) : "")
            guard let id = Int(idText), id >= 0, id < literals.count else {
                return ns.substring(with: m.range)
            }
            if !simple || !temporaryFile(literals[id]) { return ns.substring(with: m.range) }
            cleanup()
            return " "
        }

        if RiskText.match(#"\b(?:os\.(?:remove|unlink|rmdir|removedirs|replace)|shutil\.rmtree|fs\.(?:rm|unlink)(?:Sync)?|rmtree|unlink|rmdir)\s*\(|\bfrom\s+os\s+import\s+remove\b"#, rest) {
            alert("Data loss", "The script can delete or replace files or directories.")
        }

        if simple && pythonInspection(calls, literals) { return }
        if previous == caution.count + high.count {
            warn("Python code", "The script includes operations outside the recognized local read and display subset.")
        }
    }

    /// Scan.PythonInspection: reduce an intentionally small expression grammar.
    /// Only known literal paths, file readers and data values may flow on.
    private func pythonInspection(_ calls: String, _ literals: [String]) -> Bool {
        if calls.utf16.count > 8192 || literals.count > 128 { return false }
        var variables: [String: String] = [:]
        var json = false
        var file = false
        var display = false

        for rawLine in calls.split(whereSeparator: { $0 == ";" || $0 == "\n" }) {
            let part = RiskText.trim(String(rawLine))
            if part.isEmpty { continue }
            if RiskText.match(#"^(?:import (?:json|pathlib)(?:,\s*(?:json|pathlib))?|from pathlib import Path)$"#, part) {
                continue
            }

            let nsPart = part as NSString
            let assign = RiskText.firstMatch(#"^([a-zA-Z_]\w*)\s*=(?!=)\s*"#, part)
            var name = ""
            if let assign, assign.range(at: 1).location != NSNotFound {
                name = nsPart.substring(with: assign.range(at: 1))
            }
            let assignLength = assign?.range.length ?? 0
            let success = assign != nil
            if success && RiskText.isWord(name, "json open print Path pathlib len sorted str list") {
                return false
            }

            var expr = RiskText.transform(#"(?<![\w.])\b[a-zA-Z_]\w*\b"#, nsPart.substring(from: assignLength)) { m, ns in
                let token = ns.substring(with: m.range)
                return variables[token] ?? token
            }
            expr = RiskText.replaceAll(#"\s+"#, expr, "")
            expr = RiskText.transform(#"@(\d+):"#, expr) { m, ns in
                let idText = ns.substring(with: m.range(at: 1))
                guard let id = Int(idText), id >= 0, id < literals.count else { return "~" }
                let value = literals[id]
                if RiskText.isWord(value, "r rb rt") { return "READ" }
                if RiskText.isWord(value, "utf-8 utf8 utf-8-sig ascii") { return "ENC" }
                if RiskText.match(#"^(?:[a-zA-Z]:)?[\w ./\\-]+\.(?i:json|jsonl|txt|csv|md|log|py|cs|yaml|yml)$"#, value)
                    && !value.hasPrefix("//") && !value.hasPrefix("\\")
                    && !RiskText.match(#"\\(?:[0-9xuU]|N\{)"#, value) {
                    return "!"
                }
                return "~"
            }
            // Do not treat a user-supplied identifier as a literal marker.
            if RiskText.match(#"\b(?:READ|ENC)\b"#, part) { return false }

            expr = RiskText.replaceAll(#"\b(?:pathlib\.)?Path\(!\)"#, expr, "^")
            expr = RiskText.replaceAll(#"\bopen\([!^](?:,READ)?(?:,encoding=ENC)?\)"#, expr, "%")
            expr = expr.replacingOccurrences(of: "!", with: "~")
            if expr.contains("%") || expr.contains("^.read_") { file = true }
            expr = RiskText.replaceAll(#"(?:%\.read\(\)|\^\.read_text\((?:encoding=ENC)?\)|\^\.read_bytes\(\))"#, expr, "~")
            if expr.contains("json.load") { json = true }
            expr = RiskText.replaceAll(#"\bjson\.load[s]?\([~%]\)"#, expr, "~")
            expr = RiskText.replaceAll(#"\b(?:ENC|READ)\b|\b\d+\b"#, expr, "~")

            for _ in 0..<16 {
                let reduced = RiskText.replaceAll(
                    #"~(?:\[(?:~|~?:~?)\]|\.(?:keys|values|items|strip|splitlines)\(\)|\.get\(~(?:,~)?\))|\b(?:len|str|list|sorted|json\.dumps)\(~\)"#,
                    expr, "~")
                if expr == reduced { break }
                expr = reduced
            }

            if success && RiskText.isWord(expr, "~ ^ %") {
                variables[name] = expr
            } else if !success && RiskText.match(#"^print\(~(?:,~)*\)$"#, expr) {
                display = true
            } else {
                return false
            }
        }

        if !display { return false }
        if file && json {
            inspect("JSON inspection", "Reads local JSON and prints selected metadata or counts.")
        } else if file {
            inspect("Python read", "Reads a local file and displays information from it.")
        } else {
            inspect("Python display", "Prints values using recognized Python expressions.")
        }
        return true
    }
}
