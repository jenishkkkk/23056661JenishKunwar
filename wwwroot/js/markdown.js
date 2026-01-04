// Markdown rendering using Marked.js
window.markdownPreview = {
    render: function(markdown) {
        if (!markdown) return '';
        
        // Use marked if available, otherwise return plain text
        if (typeof marked !== 'undefined') {
            return marked.parse(markdown);
        }
        
        // Fallback: Simple markdown-to-HTML converter
        let html = markdown
            // Headers
            .replace(/^### (.*$)/gim, '<h3>$1</h3>')
            .replace(/^## (.*$)/gim, '<h2>$1</h2>')
            .replace(/^# (.*$)/gim, '<h1>$1</h1>')
            // Bold
            .replace(/\*\*(.*)\*\*/gim, '<strong>$1</strong>')
            .replace(/\_\_(.*\_\_)/gim, '<strong>$1</strong>')
            // Italic
            .replace(/\*(.*)\*/gim, '<em>$1</em>')
            .replace(/\_(.*\_)/gim, '<em>$1</em>')
            // Links
            .replace(/\[(.*?)\]\((.*?)\)/gim, "<a href='$2'>$1</a>")
            // Line breaks
            .replace(/\n$/gim, '<br />');
        
        return html;
    },
    
    insertMarkdown: function(textarea, prefix, suffix) {
        const start = textarea.selectionStart;
        const end = textarea.selectionEnd;
        const selectedText = textarea.value.substring(start, end);
        const beforeText = textarea.value.substring(0, start);
        const afterText = textarea.value.substring(end);
        
        textarea.value = beforeText + prefix + selectedText + suffix + afterText;
        textarea.selectionStart = start + prefix.length;
        textarea.selectionEnd = end + prefix.length;
        textarea.focus();
        
        // Trigger input event to update binding
        textarea.dispatchEvent(new Event('input', { bubbles: true }));
    }
};

// Auto-save functionality
window.autoSave = {
    save: function(key, data) {
        try {
            localStorage.setItem('draft_' + key, JSON.stringify(data));
            return true;
        } catch (e) {
            console.error('Auto-save failed:', e);
            return false;
        }
    },
    
    load: function(key) {
        try {
            const data = localStorage.getItem('draft_' + key);
            return data ? JSON.parse(data) : null;
        } catch (e) {
            console.error('Auto-load failed:', e);
            return null;
        }
    },
    
    clear: function(key) {
        try {
            localStorage.removeItem('draft_' + key);
            return true;
        } catch (e) {
            console.error('Auto-clear failed:', e);
            return false;
        }
    }
};
