(function(){
  window.editor = {
    // For textarea selection (legacy helpers)
    getSelectionRange: function(element){
      if(!element) return { start: 0, end: 0 };
      try {
        return { start: element.selectionStart || 0, end: element.selectionEnd || 0 };
      } catch(e) {
        return { start: 0, end: 0 };
      }
    },

    // ContentEditable helpers
    applyCmd: function(el, cmd, value){
      if(el && el.focus) el.focus();
      try {
        document.execCommand(cmd, false, value || null);
      } catch(e) {
        console.warn('execCommand failed', cmd, e);
      }
    },
    getHtml: function(el){
      return el && el.innerHTML ? el.innerHTML : '';
    },
    setHtml: function(el, html){
      if(el) el.innerHTML = html || '';
    }
  };
})();
